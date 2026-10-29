using App.Models;
using SQLite;

namespace App.Services;

public class DatabaseService : IDatabaseService
{
    private SQLiteAsyncConnection? _db;
    private readonly SemaphoreSlim _semaphore = new(1, 1);

    public async Task InitAsync()
    {
        if (_db is not null) return;

        await _semaphore.WaitAsync();
        try
        {
            if (_db is not null) return;

            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "retro_rpg.db");
            _db = new SQLiteAsyncConnection(dbPath);

            await _db.CreateTableAsync<Character>();
            await _db.CreateTableAsync<QuestItem>();
            await _db.CreateTableAsync<InventoryItem>();

            // Karakter kontrolü ve ilk değerler
            var existingChar = await _db.Table<Character>().FirstOrDefaultAsync();
            if (existingChar == null)
            {
                var newChar = new Character
                {
                    Id = 1,
                    Name = "Piksel Şövalye",
                    Level = 1,
                    CurrentXp = 0,
                    CurrentHp = 75,
                    MaxHp = 100,
                    Hunger = 60, // 60/100: Kullanıcı hemen besleyebilsin
                    Stamina = 50, // 50/100: Kullanıcı hemen dinlenebilsin
                    Gold = 50,
                    FoodCount = 5,
                    BaseStrength = 10,
                    BaseDefense = 5,
                    LastTickAt = DateTime.UtcNow
                };
                await _db.InsertAsync(newChar);
            }
            else if (existingChar.Hunger >= 100 && existingChar.Stamina >= 100)
            {
                // Mevcut karakter doluysa ilk test için değerleri aç/dinlenmeye uygun yap
                existingChar.Hunger = 60;
                existingChar.Stamina = 50;
                existingChar.CurrentHp = Math.Min(existingChar.CurrentHp, 80);
                await _db.UpdateAsync(existingChar);
            }

            // Seed initial Shop / Inventory items if table is empty
            var existingItems = await _db.Table<InventoryItem>().CountAsync();
            if (existingItems == 0)
            {
                var seedItems = new List<InventoryItem>
                {
                    new() { Name = "Demir Kılıç", Description = "Keskin bir retro kılıç. (+8 Güç)", Type = ItemType.Weapon, Price = 60, BonusStrength = 8, IconKey = "sword", IsPurchased = false, IsEquipped = false },
                    new() { Name = "Mithril Kılıç", Description = "Efsanevi parıldayan kılıç. (+20 Güç)", Type = ItemType.Weapon, Price = 180, BonusStrength = 20, IconKey = "sword", IsPurchased = false, IsEquipped = false },
                    new() { Name = "Deri Zırh", Description = "Hafif ve dayanıklı deri zırh. (+5 Defans)", Type = ItemType.Armor, Price = 45, BonusDefense = 5, IconKey = "shield", IsPurchased = false, IsEquipped = false },
                    new() { Name = "Şövalye Plaka Zırhı", Description = "Ağır çelik göğüslük. (+15 Defans)", Type = ItemType.Armor, Price = 150, BonusDefense = 15, IconKey = "shield", IsPurchased = false, IsEquipped = false },
                    new() { Name = "Büyük Can İksiri", Description = "Canı 50 puan anında yeniler.", Type = ItemType.Potion, Price = 25, HealAmount = 50, IconKey = "potion", IsPurchased = false, IsEquipped = false },
                    new() { Name = "Kızarmış But", Description = "Açlığı 35 puan doyurur.", Type = ItemType.Food, Price = 15, IconKey = "meat", IsPurchased = false, IsEquipped = false }
                };

                await _db.InsertAllAsync(seedItems);
            }

            // Seed sample starting quests if empty
            var existingQuests = await _db.Table<QuestItem>().CountAsync();
            if (existingQuests == 0)
            {
                var sampleQuests = new List<QuestItem>
                {
                    new() { Title = "1 Bardak Su İç", Description = "Gerçek hayatta hidrasyon çok önemli!", Difficulty = QuestDifficulty.Easy, IsCompleted = false },
                    new() { Title = "30 Dakika Odaklanarak Çalış", Description = "Telefonu bırak ve hedefine odaklan.", Difficulty = QuestDifficulty.Medium, IsCompleted = false },
                    new() { Title = "1 Saat Yürüyüş / Egzersiz Yap", Description = "Fiziksel zindeliğini koru.", Difficulty = QuestDifficulty.Hard, IsCompleted = false }
                };
                await _db.InsertAllAsync(sampleQuests);
            }
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<Character> GetCharacterAsync()
    {
        await InitAsync();
        var character = await _db!.Table<Character>().FirstOrDefaultAsync();
        return character ?? new Character();
    }

    public async Task SaveCharacterAsync(Character character)
    {
        await InitAsync();
        await _db!.InsertOrReplaceAsync(character);
    }

    public async Task<List<QuestItem>> GetQuestsAsync()
    {
        await InitAsync();
        return await _db!.Table<QuestItem>().OrderBy(q => q.IsCompleted).ThenByDescending(q => q.Id).ToListAsync();
    }

    public async Task AddQuestAsync(QuestItem quest)
    {
        await InitAsync();
        await _db!.InsertAsync(quest);
    }

    public async Task UpdateQuestAsync(QuestItem quest)
    {
        await InitAsync();
        await _db!.UpdateAsync(quest);
    }

    public async Task DeleteQuestAsync(int id)
    {
        await InitAsync();
        await _db!.DeleteAsync<QuestItem>(id);
    }

    public async Task<List<InventoryItem>> GetInventoryItemsAsync()
    {
        await InitAsync();
        return await _db!.Table<InventoryItem>().ToListAsync();
    }

    public async Task AddInventoryItemAsync(InventoryItem item)
    {
        await InitAsync();
        await _db!.InsertAsync(item);
    }

    public async Task UpdateInventoryItemAsync(InventoryItem item)
    {
        await InitAsync();
        await _db!.UpdateAsync(item);
    }
}
