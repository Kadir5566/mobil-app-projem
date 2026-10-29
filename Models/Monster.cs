namespace App.Models;

public class Monster
{
    public string Name { get; set; } = "Yeşil Balçık";
    public int Level { get; set; } = 1;
    public int CurrentHp { get; set; } = 35;
    public int MaxHp { get; set; } = 35;
    public int Attack { get; set; } = 8;
    public int Defense { get; set; } = 2;
    public int RewardXp { get; set; } = 25;
    public int RewardGold { get; set; } = 20;
    public string SpriteKey { get; set; } = "slime"; // slime, goblin, skeleton, dragon
}
