using App.Models;

namespace App.Services;

public interface IQuestService
{
    Task<List<QuestItem>> GetAllQuestsAsync();
    Task CreateQuestAsync(string title, string description, QuestDifficulty difficulty);
    Task CompleteQuestAsync(int questId);
    Task DeleteQuestAsync(int questId);
}
