using SQLite;

namespace App.Models;

[Table("Characters")]
public class Character
{
    [PrimaryKey]
    public int Id { get; set; } = 1;

    public string Name { get; set; } = "Piksel Kahraman";
    public int Level { get; set; } = 1;
    public int CurrentXp { get; set; } = 0;
    
    [Ignore]
    public int MaxXp => Level * 100;

    // Temel Yaşam / Tamagotchi Barları
    public int CurrentHp { get; set; } = 100;
    public int MaxHp { get; set; } = 100;
    public int Hunger { get; set; } = 100; // 0 - 100 (100 tok, 0 aç)
    public int Stamina { get; set; } = 100; // 0 - 100 (Zindan için)
    public int Gold { get; set; } = 50;
    public int FoodCount { get; set; } = 5;

    // Savaş Değerleri
    public int BaseStrength { get; set; } = 12;
    public int BaseDefense { get; set; } = 6;

    // Zaman Damgası
    public DateTime LastTickAt { get; set; } = DateTime.UtcNow;
}
