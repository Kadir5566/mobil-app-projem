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

    public async Task<List<InventoryItem>> GetAllItemsAsync()
    {
        return await _databaseService.GetInventoryItemsAsync();
    }

    public async Task<List<InventoryItem>> GetEquippedItemsAsync()
    {
        var items = await _databaseService.GetInventoryItemsAsync();
        return items.Where(i => i.IsEquipped).ToList();
    }

    public async Task<bool> BuyItemAsync(int itemId)
    {
        var items = await _databaseService.GetInventoryItemsAsync();
        var item = items.FirstOrDefault(i => i.Id == itemId);
        if (item == null) return false;

        var hero = _gameStateService.CurrentCharacter;
        if (hero.Gold < item.Price) return false;

        hero.Gold -= item.Price;
        item.IsPurchased = true;

        if (item.Type == ItemType.Food)
        {
            // Erzak direkt karaktere eklenir
            hero.FoodCount++;
            item.IsPurchased = false; // Tekrar satın alınabilir
        }

        await _databaseService.SaveCharacterAsync(hero);
        await _databaseService.UpdateInventoryItemAsync(item);
        await _gameStateService.RefreshStatsWithEquipmentAsync();

        return true;
    }

    public async Task ToggleEquipAsync(int itemId)
    {
        var items = await _databaseService.GetInventoryItemsAsync();
        var item = items.FirstOrDefault(i => i.Id == itemId);
        if (item == null || !item.IsPurchased) return;

        if (item.IsEquipped)
        {
            item.IsEquipped = false;
        }
        else
        {
            // Aynı türdeki diğer kuşanılmış eşyayı çıkar
            var sameTypeEquipped = items.FirstOrDefault(i => i.Type == item.Type && i.IsEquipped);
            if (sameTypeEquipped != null)
            {
                sameTypeEquipped.IsEquipped = false;
                await _databaseService.UpdateInventoryItemAsync(sameTypeEquipped);
            }

            item.IsEquipped = true;
        }

        await _databaseService.UpdateInventoryItemAsync(item);
        await _gameStateService.RefreshStatsWithEquipmentAsync();
    }
}
