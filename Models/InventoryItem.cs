using SQLite;

namespace App.Models;

public enum ItemType
{
    Weapon = 1,
    Armor = 2,
    Potion = 3,
    Food = 4
}

[Table("InventoryItems")]
public class InventoryItem
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public ItemType Type { get; set; } = ItemType.Weapon;
    public int Price { get; set; }
    public int BonusStrength { get; set; }
    public int BonusDefense { get; set; }
    public int HealAmount { get; set; }
    public bool IsEquipped { get; set; }
    public bool IsPurchased { get; set; }
    public string IconKey { get; set; } = "sword"; // sword, shield, potion, meat
}
