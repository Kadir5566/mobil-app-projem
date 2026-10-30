using App.Models;

namespace App.Services;

public class ItemService : IItemService
{
    private readonly IDatabaseService _databaseService;
    private readonly IGameStateService _gameStateService;

    public event Action? OnInventoryChanged;

    public ItemService(IDatabaseService databaseService, IGameStateService gameStateService)
    {
        _databaseService = databaseService;
        _gameStateService = gameStateService;
    }

    public async Task<List<GameItem>> GetAllItemsAsync()
    {
        try
        {
            var items = await _databaseService.GetGameItemsAsync();
            return items ?? GameItemCatalog.GetDefaults();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[ItemService.GetAllItemsAsync Error] {ex}");
            return GameItemCatalog.GetDefaults();
        }
    }

    public async Task<List<GameItem>> GetInventoryItemsAsync()
    {
        var all = await GetAllItemsAsync();
        return all.Where(i => i.IsPurchased || i.IsEquipped || 
                             (i.Category == ItemCategory.Bomb && i.Quantity > 0) || 
                             (i.Category == ItemCategory.Potion && i.Quantity > 0))
                  .ToList();
    }

    public async Task<GameItem?> GetEquippedWeaponAsync()
    {
        var all = await GetAllItemsAsync();
        return all.FirstOrDefault(i => i.Category == ItemCategory.Weapon && i.IsEquipped);
    }

    public async Task<GameItem?> GetEquippedArmorAsync()
    {
        var all = await GetAllItemsAsync();
        return all.FirstOrDefault(i => i.Category == ItemCategory.Armor && i.IsEquipped);
    }

    public async Task<int> GetTotalBonusStrengthAsync()
    {
        var weapon = await GetEquippedWeaponAsync();
        return weapon?.BonusStrength ?? 0;
    }

    public async Task<int> GetTotalBonusDefenseAsync()
    {
        var armor = await GetEquippedArmorAsync();
        return armor?.BonusDefense ?? 0;
    }

    public async Task<int> GetBombCountAsync()
    {
        var all = await GetAllItemsAsync();
        var bomb = all.FirstOrDefault(i => i.Category == ItemCategory.Bomb);
        return bomb != null ? Math.Max(0, bomb.Quantity) : 0;
    }

    public async Task<int> GetPotionCountAsync()
    {
        var all = await GetAllItemsAsync();
        var potion = all.FirstOrDefault(i => i.Category == ItemCategory.Potion);
        return potion != null ? Math.Max(0, potion.Quantity) : 0;
    }

    public async Task<bool> BuyItemAsync(int itemId)
    {
        try
        {
            var items = await GetAllItemsAsync();
            var item = items.FirstOrDefault(i => i.Id == itemId);
            if (item == null) return false;

            var hero = _gameStateService.CurrentCharacter;
            if (hero.Gold < item.Price) return false;

            hero.Gold -= item.Price;

            if (item.Category == ItemCategory.Bomb)
            {
                item.Quantity = Math.Max(0, item.Quantity) + 1;
                item.IsPurchased = true;
            }
            else if (item.Category == ItemCategory.Potion)
            {
                item.Quantity = Math.Max(0, item.Quantity) + 1;
                item.IsPurchased = true;
            }
            else if (item.Category == ItemCategory.Food)
            {
                hero.FoodCount++;
                item.IsPurchased = false;
            }
            else
            {
                item.IsPurchased = true;
            }

            await _databaseService.SaveCharacterAsync(hero);
            await _databaseService.SaveGameItemAsync(item);
            await _gameStateService.RefreshStatsAsync();

            OnInventoryChanged?.Invoke();
            return true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[ItemService.BuyItemAsync Error] {ex}");
            return false;
        }
    }

    public async Task<bool> ToggleEquipAsync(int itemId)
    {
        try
        {
            var items = await GetAllItemsAsync();
            var item = items.FirstOrDefault(i => i.Id == itemId);
            if (item == null || !item.IsPurchased) return false;

            if (item.Category != ItemCategory.Weapon && item.Category != ItemCategory.Armor) return false;

            if (item.IsEquipped)
            {
                item.IsEquipped = false;
                await _databaseService.SaveGameItemAsync(item);
            }
            else
            {
                // Unequip any other equipped item in the same category (one weapon, one armor rule)
                var sameCategoryEquipped = items.FirstOrDefault(i => i.Category == item.Category && i.IsEquipped && i.Id != item.Id);
                if (sameCategoryEquipped != null)
                {
                    sameCategoryEquipped.IsEquipped = false;
                    await _databaseService.SaveGameItemAsync(sameCategoryEquipped);
                }

                item.IsEquipped = true;
                await _databaseService.SaveGameItemAsync(item);
            }

            await _gameStateService.RefreshStatsAsync();
            OnInventoryChanged?.Invoke();
            return true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[ItemService.ToggleEquipAsync Error] {ex}");
            return false;
        }
    }

    public async Task<bool> ConsumeBombAsync()
    {
        try
        {
            var all = await GetAllItemsAsync();
            var bomb = all.FirstOrDefault(i => i.Category == ItemCategory.Bomb && i.Quantity > 0);
            if (bomb == null) return false;

            bomb.Quantity--;
            if (bomb.Quantity <= 0)
            {
                bomb.IsPurchased = false;
            }

            await _databaseService.SaveGameItemAsync(bomb);
            OnInventoryChanged?.Invoke();
            return true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[ItemService.ConsumeBombAsync Error] {ex}");
            return false;
        }
    }

    public async Task<bool> ConsumePotionAsync()
    {
        try
        {
            var all = await GetAllItemsAsync();
            var potion = all.FirstOrDefault(i => i.Category == ItemCategory.Potion && i.Quantity > 0);
            if (potion == null) return false;

            potion.Quantity--;
            if (potion.Quantity <= 0)
            {
                potion.IsPurchased = false;
            }

            await _databaseService.SaveGameItemAsync(potion);
            await _gameStateService.HealHeroAsync(potion.HealAmount > 0 ? potion.HealAmount : 50);
            OnInventoryChanged?.Invoke();
            return true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[ItemService.ConsumePotionAsync Error] {ex}");
            return false;
        }
    }
}