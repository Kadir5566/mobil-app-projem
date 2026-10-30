using App.Models;

namespace App.Services;

public interface IInventoryService
{
    Task<List<Item>> GetAllItemsAsync();
    Task<List<Item>> GetEquippedItemsAsync();
    Task<bool> BuyItemAsync(int itemId);
    Task ToggleEquipAsync(int itemId);
}
