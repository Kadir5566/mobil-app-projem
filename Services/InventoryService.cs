using App.Models;

namespace App.Services;

public class InventoryService : IInventoryService
{
    private readonly IDatabaseService _databaseService;
    private readonly IGameStateService _gameStateService;

    public InventoryService(IDatabaseService databaseService, IGameStateService gameStateService)
    {
        _databaseService = databaseService;
        _gameStateService = gameStateService;
    }

    public async Task<List<Item>> GetAllItemsAsync()
    {
        try
        {
            var list = await _databaseService.GetItemsAsync();
            return list ?? new List<Item>();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[InventoryService.GetAllItemsAsync Error] {ex}");
            return new List<Item>();
        }
    }

    public async Task<List<Item>> GetEquippedItemsAsync()
    {
        try
        {
            var items = await GetAllItemsAsync();
            return items.Where(i => i.IsEquipped).ToList();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[InventoryService.GetEquippedItemsAsync Error] {ex}");
            return new List<Item>();
        }
    }

    public async Task<bool> BuyItemAsync(int itemId)
    {
        try
        {
            var items = await GetAllItemsAsync();
            var item = items.FirstOrDefault(i => i.Id == itemId);
            if (item == null) return false;

            var hero = _gameStateService.CurrentCharacter;
            if (hero == null || hero.Gold < item.Price) return false;

            hero.Gold -= item.Price;

            if (item.Type == ItemType.Bomb)
            {
                // Siyah Bomba tek kullanımlık bir eşyadır, adet stoklanır
                item.Quantity = Math.Max(0, item.Quantity) + 1;
                item.IsPurchased = true;
            }
            else if (item.Type == ItemType.Potion)
            {
                // Can İksiri de stoklanır
                item.Quantity = Math.Max(0, item.Quantity) + 1;
                item.IsPurchased = true;
            }
            else if (item.Type == ItemType.Food)
            {
                // Erzak doğrudan karaktere eklenir
                hero.FoodCount++;
                item.IsPurchased = false;
            }
            else
            {
                // Silahlar (Alev Kılıcı, Demir Kılıç) ve Zırhlar
                item.IsPurchased = true;
            }

            await _databaseService.SavePlayerStatsAsync(hero);
            await _databaseService.UpdateItemAsync(item);
            await _gameStateService.RefreshStatsWithEquipmentAsync();

            return true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[InventoryService.BuyItemAsync Error] {ex}");
            return false;
        }
    }

    public async Task ToggleEquipAsync(int itemId)
    {
        try
        {
            var items = await GetAllItemsAsync();
            var item = items.FirstOrDefault(i => i.Id == itemId);
            if (item == null || !item.IsPurchased) return;

            // Yalnızca Silah ve Zırh kuşanılabilir
            if (item.Type != ItemType.Weapon && item.Type != ItemType.Armor) return;

            if (item.IsEquipped)
            {
                item.IsEquipped = false;
            }
            else
            {
                // Aynı türdeki diğer kuşanılmış eşyayı çıkar (Tek kılıç, tek zırh kuralı)
                var sameTypeEquipped = items.FirstOrDefault(i => i.Type == item.Type && i.IsEquipped && i.Id != item.Id);
                if (sameTypeEquipped != null)
                {
                    sameTypeEquipped.IsEquipped = false;
                    await _databaseService.UpdateItemAsync(sameTypeEquipped);
                }

                item.IsEquipped = true;
            }

            await _databaseService.UpdateItemAsync(item);
            await _gameStateService.RefreshStatsWithEquipmentAsync();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[InventoryService.ToggleEquipAsync Error] {ex}");
        }
    }
}