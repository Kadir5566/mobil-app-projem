using SQLite;

namespace App.Models;

public enum QuestDifficulty
{
    Easy = 1,
    Medium = 2,
    Hard = 3
}

[Table("Quests")]
public class QuestItem
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public QuestDifficulty Difficulty { get; set; } = QuestDifficulty.Easy;
    public bool IsCompleted { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }

    [Ignore]
    public int RewardXp => Difficulty switch
    {
        QuestDifficulty.Easy => 30,
        QuestDifficulty.Medium => 75,
        QuestDifficulty.Hard => 180,
        _ => 30
    };

    [Ignore]
    public int RewardGold => Difficulty switch
    {
        QuestDifficulty.Easy => 20,
        QuestDifficulty.Medium => 50,
        QuestDifficulty.Hard => 120,
        _ => 20
    };

    [Ignore]
    public int RewardFood => Difficulty switch
    {
        QuestDifficulty.Easy => 1,
        QuestDifficulty.Medium => 2,
        QuestDifficulty.Hard => 4,
        _ => 1
    };
}
