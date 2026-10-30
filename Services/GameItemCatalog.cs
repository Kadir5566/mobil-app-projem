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
                Name = "Demir Kılıç",
                Description = "Sağlam ve keskin demir kılıç. (+8 Güç)",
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
                Name = "Mithril Kılıç",
                Description = "Göz alıcı mavi ışık saçan elf kılıcı. (+20 Güç)",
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
                Name = "Alev Kılıcı",
                Description = "Kadim ejderha alevleriyle dövülmüş efsanevi silah. (+35 Güç)",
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
                Name = "Deri Zırh",
                Description = "Hafif ve dayanıklı deri yelek. (+5 Defans)",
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
                Name = "Şövalye Plaka Zırhı",
                Description = "Ağır ve geçilmez çelik göğüslük. (+15 Defans)",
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
                Name = "Siyah Bomba",
                Description = "Zindanda canavarlara fırlatılan yıkıcı patlayıcı. (85 Hasar)",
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
                Name = "Büyük Can İksiri",
                Description = "Zindanda canı 50 puan anında yeniler.",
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
                Name = "Kızarmış But",
                Description = "Lezzetli kamp eti. Açlığı 35 puan doyurur.",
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