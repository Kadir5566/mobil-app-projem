using App.Models;

namespace App.Services;

public interface IDatabaseService
{
    Task InitAsync();
    
    // PlayerStats / Character Tablosu
    Task<PlayerStats> GetPlayerStatsAsync();
    Task SavePlayerStatsAsync(PlayerStats stats);
    Task<Character> GetCharacterAsync();
    Task SaveCharacterAsync(Character character);

    // Gerçek Hayat Görevleri (Quests)
    Task<List<QuestItem>> GetQuestsAsync();
    Task AddQuestAsync(QuestItem quest);
    Task UpdateQuestAsync(QuestItem quest);
    Task DeleteQuestAsync(int id);

    // Items / Eşyalar Tablosu
    Task<List<Item>> GetItemsAsync();
    Task AddItemAsync(Item item);
    Task UpdateItemAsync(Item item);
    Task<List<InventoryItem>> GetInventoryItemsAsync();
    Task UpdateInventoryItemAsync(InventoryItem item);
}
