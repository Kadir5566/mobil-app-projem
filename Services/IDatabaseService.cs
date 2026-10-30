using App.Models;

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

    // Items & Blacksmith
    Task<List<GameItem>> GetGameItemsAsync();
    Task SaveGameItemAsync(GameItem item);
}