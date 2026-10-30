using SQLite;

namespace App.Models;

public enum ItemType
{
    Weapon = 1,
    Armor = 2,
    Potion = 3,
    Food = 4,
    Bomb = 5
}

[Table("Items")]
public class Item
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
    public int DamageAmount { get; set; } // Siyah Bomba patlama hasarı
    public bool IsEquipped { get; set; }
    public bool IsPurchased { get; set; }
    public int Quantity { get; set; } = 1; // Stok / adet (Bomba, İksir için)
    public string IconKey { get; set; } = "sword"; // sword, shield, potion, meat, flamesword, bomb, blacksmith
}
