using SQLite;

namespace App.Models;

public enum ItemCategory
{
    Weapon = 1,
    Armor = 2,
    Potion = 3,
    Food = 4,
    Bomb = 5
}

[Table("GameItems")]
public class GameItem
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public ItemCategory Category { get; set; } = ItemCategory.Weapon;
    public int Price { get; set; }
    public int BonusStrength { get; set; }
    public int BonusDefense { get; set; }
    public int HealAmount { get; set; }
    public int DamageAmount { get; set; }
    public bool IsEquipped { get; set; }
    public bool IsPurchased { get; set; }
    public int Quantity { get; set; } = 1;
    public string IconKey { get; set; } = "sword";
}