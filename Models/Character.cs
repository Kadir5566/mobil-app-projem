using SQLite;

namespace App.Models;

[Table("Characters")]
public class Character
{
    [PrimaryKey]
    public int Id { get; set; } = 1;

    public string Name { get; set; } = "Pixel Knight";
    public int Level { get; set; } = 1;
    public int CurrentXp { get; set; } = 0;
    public int RequiredXp { get; set; } = 100;
    
    [Ignore]
    public int MaxXp => RequiredXp > 0 ? RequiredXp : Level * 100;

    // Core Survival / Tamagotchi Bars
    public int CurrentHp { get; set; } = 80;
    public int MaxHp { get; set; } = 100;
    public int Hunger { get; set; } = 60; // 0 - 100 (100 full, 0 starving)
    public int Stamina { get; set; } = 50; // 0 - 100 (used for Dungeon)
    public int Gold { get; set; } = 80;
    public int FoodCount { get; set; } = 5;

    // Combat Stats
    public int BaseStrength { get; set; } = 12;
    public int BaseDefense { get; set; } = 6;

    // Timestamp
    public DateTime LastTickAt { get; set; } = DateTime.UtcNow;
}