using App.Models;

namespace App.Services;

public interface IInventoryService
{
    Task<List<InventoryItem>> GetAllItemsAsync();
    Task<List<InventoryItem>> GetEquippedItemsAsync();
    Task<bool> BuyItemAsync(int itemId);
    Task ToggleEquipAsync(int itemId);
}
