using App.Models;

namespace App.Services;

public static class GameItemCatalog
{
    public static List<GameItem> GetDefaults()
    {
        return new List<GameItem>
        {
            new()
            {
                Id = 1,
                Name = "Iron Sword",
                Description = "Sturdy and sharp iron sword. (+8 STR)",
                Category = ItemCategory.Weapon,
                Price = 60,
                BonusStrength = 8,
                IconKey = "sword",
                IsPurchased = false,
                IsEquipped = false,
                Quantity = 1
            },
            new()
            {
                Id = 2,
                Name = "Mithril Sword",
                Description = "Radiant blue elven blade. (+20 STR)",
                Category = ItemCategory.Weapon,
                Price = 180,
                BonusStrength = 20,
                IconKey = "sword",
                IsPurchased = false,
                IsEquipped = false,
                Quantity = 1
            },
            new()
            {
                Id = 3,
                Name = "Flame Sword",
                Description = "Legendary weapon forged in ancient dragonfire. (+35 STR)",
                Category = ItemCategory.Weapon,
                Price = 260,
                BonusStrength = 35,
                IconKey = "flamesword",
                IsPurchased = false,
                IsEquipped = false,
                Quantity = 1
            },
            new()
            {
                Id = 4,
                Name = "Leather Armor",
                Description = "Light and durable leather vest. (+5 DEF)",
                Category = ItemCategory.Armor,
                Price = 45,
                BonusDefense = 5,
                IconKey = "shield",
                IsPurchased = false,
                IsEquipped = false,
                Quantity = 1
            },
            new()
            {
                Id = 5,
                Name = "Knight Plate Armor",
                Description = "Heavy, impenetrable steel breastplate. (+15 DEF)",
                Category = ItemCategory.Armor,
                Price = 150,
                BonusDefense = 15,
                IconKey = "shield",
                IsPurchased = false,
                IsEquipped = false,
                Quantity = 1
            },
            new()
            {
                Id = 6,
                Name = "Black Bomb",
                Description = "Destructive explosive thrown at dungeon monsters. (85 DMG)",
                Category = ItemCategory.Bomb,
                Price = 40,
                DamageAmount = 85,
                IconKey = "bomb",
                IsPurchased = false,
                IsEquipped = false,
                Quantity = 0
            },
            new()
            {
                Id = 7,
                Name = "Greater Health Potion",
                Description = "Instantly restores 50 HP in the dungeon.",
                Category = ItemCategory.Potion,
                Price = 25,
                HealAmount = 50,
                IconKey = "potion",
                IsPurchased = false,
                IsEquipped = false,
                Quantity = 0
            },
            new()
            {
                Id = 8,
                Name = "Roasted Drumstick",
                Description = "Delicious camp meat. Restores 35 Hunger.",
                Category = ItemCategory.Food,
                Price = 15,
                IconKey = "meat",
                IsPurchased = false,
                IsEquipped = false,
                Quantity = 1
            }
        };
    }
}
