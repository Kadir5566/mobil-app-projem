using App.Models;
using SQLite;

namespace App.Services;

public interface IDatabaseService
{
    Task InitAsync();
    Task<Character> GetCharacterAsync();
    Task SaveCharacterAsync(Character character);

    Task<List<QuestItem>> GetQuestsAsync();
    Task AddQuestAsync(QuestItem quest);
    Task UpdateQuestAsync(QuestItem quest);
    Task DeleteQuestAsync(int id);

    Task<List<InventoryItem>> GetInventoryItemsAsync();
    Task AddInventoryItemAsync(InventoryItem item);
    Task UpdateInventoryItemAsync(InventoryItem item);
}
