using App.Models;

namespace App.Services;

public interface IItemService
{
    event Action? OnInventoryChanged;

    Task<List<GameItem>> GetAllItemsAsync();
    Task<List<GameItem>> GetInventoryItemsAsync();
    Task<GameItem?> GetEquippedWeaponAsync();
    Task<GameItem?> GetEquippedArmorAsync();
    Task<int> GetTotalBonusStrengthAsync();
    Task<int> GetTotalBonusDefenseAsync();
    Task<int> GetBombCountAsync();
    Task<int> GetPotionCountAsync();

    Task<bool> BuyItemAsync(int itemId);
    Task<bool> ToggleEquipAsync(int itemId);
    Task<bool> ConsumeBombAsync();
    Task<bool> ConsumePotionAsync();
}