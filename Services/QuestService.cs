using App.Models;

namespace App.Services;

public class QuestService : IQuestService
{
    private readonly IDatabaseService _databaseService;
    private readonly IGameStateService _gameStateService;

    public QuestService(IDatabaseService databaseService, IGameStateService gameStateService)
    {
        _databaseService = databaseService;
        _gameStateService = gameStateService;
    }

    public async Task<List<QuestItem>> GetAllQuestsAsync()
    {
        return await _databaseService.GetQuestsAsync();
    }

    public async Task CreateQuestAsync(string title, string description, QuestDifficulty difficulty)
    {
        var quest = new QuestItem
        {
            Title = title,
            Description = description,
            Difficulty = difficulty,
            IsCompleted = false,
            CreatedAt = DateTime.UtcNow
        };
        await _databaseService.AddQuestAsync(quest);
    }

    public async Task CompleteQuestAsync(int questId)
    {
        var quests = await _databaseService.GetQuestsAsync();
        var quest = quests.FirstOrDefault(q => q.Id == questId);
        if (quest == null || quest.IsCompleted) return;

        quest.IsCompleted = true;
        quest.CompletedAt = DateTime.UtcNow;

        await _databaseService.UpdateQuestAsync(quest);

        // Add rewards to character and trigger celebration animation
        await _gameStateService.AddRewardsAsync(quest.RewardXp, quest.RewardGold, quest.RewardFood);
        await _gameStateService.TriggerHeroAnimationAsync("eat", 1000);
    }

    public async Task DeleteQuestAsync(int questId)
    {
        await _databaseService.DeleteQuestAsync(questId);
    }
}
