using App.Models;
using SQLite;

namespace App.Services;

public class DatabaseService : IDatabaseService
{
    private SQLiteAsyncConnection? _db;
    private readonly SemaphoreSlim _semaphore = new(1, 1);
    private bool _isInitialized = false;

    public async Task InitAsync()
    {
        if (_isInitialized && _db is not null) return;

        await _semaphore.WaitAsync();
        try
        {
            if (_isInitialized && _db is not null) return;

            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "retro_rpg.db");
            var conn = new SQLiteAsyncConnection(dbPath);

            // 1. Gerekli tüm tabloları güvenle oluştur
            await conn.CreateTableAsync<PlayerStats>();
            await conn.CreateTableAsync<Item>();
            await conn.CreateTableAsync<QuestItem>();

            // 2. PlayerStats Başlatma & Migrasyon
            PlayerStats? existingStats = null;
            try
            {
                existingStats = await conn.Table<PlayerStats>().FirstOrDefaultAsync();
            }
            catch
            {
                // Tablo okuma hatası olursa null kabul edilir
            }

            if (existingStats == null)
            {
                // Eski Characters veya Character tablosundan veri kurtarma denemesi
                try
                {
                    var oldChars = await conn.QueryAsync<PlayerStats>("SELECT * FROM Characters LIMIT 1");
                    if (oldChars != null && oldChars.Count > 0)
                    {
                        var c = oldChars[0];
                        if (c.RequiredXp <= 0) c.RequiredXp = Math.Max(100, c.Level * 100);
                        await conn.InsertAsync(c);
                        existingStats = c;
                    }
                }
                catch
                {
                    try
                    {
                        var oldCharAlt = await conn.QueryAsync<PlayerStats>("SELECT * FROM Character LIMIT 1");
                        if (oldCharAlt != null && oldCharAlt.Count > 0)
                        {
                            var c = oldCharAlt[0];
                            if (c.RequiredXp <= 0) c.RequiredXp = Math.Max(100, c.Level * 100);
                            await conn.InsertAsync(c);
                            existingStats = c;
                        }
                    }
                    catch
                    {
                        // Eski tablo yoksa sorun yok
                    }
                }
            }

            if (existingStats == null)
            {
                var newStats = new PlayerStats
                {
                    Id = 1,
                    Name = "Piksel Şövalye",
                    Level = 1,
                    CurrentXp = 0,
                    RequiredXp = 100,
                    CurrentHp = 80,
                    MaxHp = 100,
                    Hunger = 60,
                    Stamina = 50,
                    Gold = 80,
                    FoodCount = 5,
                    BaseStrength = 10,
                    BaseDefense = 5,
                    LastTickAt = DateTime.UtcNow
                };
                await conn.InsertAsync(newStats);
            }
            else if (existingStats.RequiredXp <= 0)
            {
                existingStats.RequiredXp = Math.Max(100, existingStats.Level * 100);
                await conn.UpdateAsync(existingStats);
            }

            // 3. Items Tablosu Başlatma & Migrasyon
            int existingItemsCount = 0;
            try
            {
                existingItemsCount = await conn.Table<Item>().CountAsync();
            }
            catch
            {
                existingItemsCount = 0;
            }

            if (existingItemsCount == 0)
            {
                try
                {
                    var oldItems = await conn.QueryAsync<Item>("SELECT * FROM InventoryItems");
                    if (oldItems != null && oldItems.Count > 0)
                    {
                        foreach (var it in oldItems)
                        {
                            it.IconKey = FixIconKey(it.IconKey, it.Type, it.Name);
                            it.Quantity = Math.Max(1, it.Quantity);
                            await conn.InsertAsync(it);
                        }
                    }
                }
                catch
                {
                    // Eski InventoryItems tablosu yoksa sorunsuz devam et
                }
            }

            // Temel ve Özel Eşyaların Tohumlanması (Seed) & İkon Onarımı
            await EnsureDefaultItemsSeededInternalAsync(conn);

            // 4. Görevler (Quests) Başlatma
            int existingQuests = 0;
            try
            {
                existingQuests = await conn.Table<QuestItem>().CountAsync();
            }
            catch
            {
                existingQuests = 0;
            }

            if (existingQuests == 0)
            {
                var sampleQuests = new List<QuestItem>
                {
                    new() { Title = "1 Bardak Su İç", Description = "Gerçek hayatta hidrasyon çok önemli!", Difficulty = QuestDifficulty.Easy, IsCompleted = false },
                    new() { Title = "30 Dakika Odaklanarak Çalış", Description = "Telefonu bırak ve hedefine odaklan.", Difficulty = QuestDifficulty.Medium, IsCompleted = false },
                    new() { Title = "1 Saat Yürüyüş / Egzersiz Yap", Description = "Fiziksel zindeliğini koru.", Difficulty = QuestDifficulty.Hard, IsCompleted = false }
                };
                await conn.InsertAllAsync(sampleQuests);
            }

            _db = conn;
            _isInitialized = true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[DatabaseService.InitAsync Error] {ex}");
        }
        finally
        {
            _semaphore.Release();
        }
    }

    private static string FixIconKey(string? iconKey, ItemType type, string? name)
    {
        if (!string.IsNullOrWhiteSpace(iconKey)) return iconKey;
        if (name != null && name.Contains("Alev", StringComparison.OrdinalIgnoreCase)) return "flamesword";
        if (name != null && name.Contains("Bomba", StringComparison.OrdinalIgnoreCase)) return "bomb";
        return type switch
        {
            ItemType.Weapon => "sword",
            ItemType.Armor => "shield",
            ItemType.Potion => "potion",
            ItemType.Food => "meat",
            ItemType.Bomb => "bomb",
            _ => "sword"
        };
    }

    private async Task EnsureDefaultItemsSeededInternalAsync(SQLiteAsyncConnection conn)
    {
        try
        {
            var existingList = await conn.Table<Item>().ToListAsync();
            var existingNames = new HashSet<string>(
                existingList.Where(i => !string.IsNullOrEmpty(i.Name)).Select(i => i.Name.Trim()),
                StringComparer.OrdinalIgnoreCase
            );

            // Varsa bozuk/null alanları onar
            foreach (var item in existingList)
            {
                bool needsUpdate = false;
                if (string.IsNullOrWhiteSpace(item.IconKey))
                {
                    item.IconKey = FixIconKey(item.IconKey, item.Type, item.Name);
                    needsUpdate = true;
                }
                if (item.Name == "Alev Kılıcı" && item.IconKey != "flamesword")
                {
                    item.IconKey = "flamesword";
                    needsUpdate = true;
                }
                if (item.Name == "Siyah Bomba" && item.IconKey != "bomb")
                {
                    item.IconKey = "bomb";
                    needsUpdate = true;
                }
                if (needsUpdate)
                {
                    await conn.UpdateAsync(item);
                }
            }

            var catalog = GetDefaultItemCatalog();
            foreach (var item in catalog)
            {
                if (!existingNames.Contains(item.Name.Trim()))
                {
                    item.Id = 0; // SQLite AutoIncrement sıradaki ID'yi atasın
                    await conn.InsertAsync(item);
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[EnsureDefaultItemsSeededInternalAsync Error] {ex}");
        }
    }

    private static List<Item> GetDefaultItemCatalog()
    {
        return new List<Item>
        {
            new() { Name = "Demir Kılıç", Description = "Keskin bir retro kılıç. (+8 Güç)", Type = ItemType.Weapon, Price = 60, BonusStrength = 8, IconKey = "sword", IsPurchased = false, IsEquipped = false, Quantity = 1 },
            new() { Name = "Mithril Kılıç", Description = "Efsanevi parıldayan kılıç. (+20 Güç)", Type = ItemType.Weapon, Price = 180, BonusStrength = 20, IconKey = "sword", IsPurchased = false, IsEquipped = false, Quantity = 1 },
            new() { Name = "Alev Kılıcı", Description = "Kadim alevlerle dövülmüş efsanevi kılıç. (+35 Güç)", Type = ItemType.Weapon, Price = 260, BonusStrength = 35, IconKey = "flamesword", IsPurchased = false, IsEquipped = false, Quantity = 1 },
            new() { Name = "Deri Zırh", Description = "Hafif ve dayanıklı deri zırh. (+5 Defans)", Type = ItemType.Armor, Price = 45, BonusDefense = 5, IconKey = "shield", IsPurchased = false, IsEquipped = false, Quantity = 1 },
            new() { Name = "Şövalye Plaka Zırhı", Description = "Ağır çelik göğüslük. (+15 Defans)", Type = ItemType.Armor, Price = 150, BonusDefense = 15, IconKey = "shield", IsPurchased = false, IsEquipped = false, Quantity = 1 },
            new() { Name = "Siyah Bomba", Description = "Zindanda canavarlara fırlatılan yıkıcı patlayıcı. (85 Hasar)", Type = ItemType.Bomb, Price = 40, DamageAmount = 85, IconKey = "bomb", IsPurchased = false, IsEquipped = false, Quantity = 0 },
            new() { Name = "Büyük Can İksiri", Description = "Canı 50 puan anında yeniler.", Type = ItemType.Potion, Price = 25, HealAmount = 50, IconKey = "potion", IsPurchased = false, IsEquipped = false, Quantity = 0 },
            new() { Name = "Kızarmış But", Description = "Açlığı 35 puan doyurur.", Type = ItemType.Food, Price = 15, IconKey = "meat", IsPurchased = false, IsEquipped = false, Quantity = 1 }
        };
    }

    public async Task<PlayerStats> GetPlayerStatsAsync()
    {
        try
        {
            await InitAsync();
            if (_db != null)
            {
                var stats = await _db.Table<PlayerStats>().FirstOrDefaultAsync();
                if (stats != null) return stats;
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[GetPlayerStatsAsync Error] {ex}");
        }

        return new PlayerStats
        {
            Id = 1,
            Name = "Piksel Şövalye",
            Level = 1,
            CurrentXp = 0,
            RequiredXp = 100,
            CurrentHp = 80,
            MaxHp = 100,
            Hunger = 60,
            Stamina = 50,
            Gold = 80,
            FoodCount = 5,
            BaseStrength = 10,
            BaseDefense = 5,
            LastTickAt = DateTime.UtcNow
        };
    }

    public async Task SavePlayerStatsAsync(PlayerStats stats)
    {
        try
        {
            await InitAsync();
            if (_db != null && stats != null)
            {
                await _db.InsertOrReplaceAsync(stats);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[SavePlayerStatsAsync Error] {ex}");
        }
    }

    public async Task<Character> GetCharacterAsync()
    {
        var stats = await GetPlayerStatsAsync();
        return new Character
        {
            Id = stats.Id,
            Name = stats.Name,
            Level = stats.Level,
            CurrentXp = stats.CurrentXp,
            RequiredXp = stats.RequiredXp,
            CurrentHp = stats.CurrentHp,
            MaxHp = stats.MaxHp,
            Hunger = stats.Hunger,
            Stamina = stats.Stamina,
            Gold = stats.Gold,
            FoodCount = stats.FoodCount,
            BaseStrength = stats.BaseStrength,
            BaseDefense = stats.BaseDefense,
            LastTickAt = stats.LastTickAt
        };
    }

    public async Task SaveCharacterAsync(Character character)
    {
        await SavePlayerStatsAsync(character);
    }

    public async Task<List<QuestItem>> GetQuestsAsync()
    {
        try
        {
            await InitAsync();
            if (_db != null)
            {
                return await _db.Table<QuestItem>().OrderBy(q => q.IsCompleted).ThenByDescending(q => q.Id).ToListAsync();
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[GetQuestsAsync Error] {ex}");
        }

        return new List<QuestItem>();
    }

    public async Task AddQuestAsync(QuestItem quest)
    {
        try
        {
            await InitAsync();
            if (_db != null && quest != null)
            {
                await _db.InsertAsync(quest);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[AddQuestAsync Error] {ex}");
        }
    }

    public async Task UpdateQuestAsync(QuestItem quest)
    {
        try
        {
            await InitAsync();
            if (_db != null && quest != null)
            {
                await _db.UpdateAsync(quest);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[UpdateQuestAsync Error] {ex}");
        }
    }

    public async Task DeleteQuestAsync(int id)
    {
        try
        {
            await InitAsync();
            if (_db != null)
            {
                await _db.DeleteAsync<QuestItem>(id);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[DeleteQuestAsync Error] {ex}");
        }
    }

    public async Task<List<Item>> GetItemsAsync()
    {
        try
        {
            await InitAsync();
            if (_db != null)
            {
                var list = await _db.Table<Item>().ToListAsync();
                if (list != null && list.Count > 0)
                {
                    // Her eşyanın alanlarını kontrol et ve garantiye al
                    foreach (var item in list)
                    {
                        item.Name ??= "Eşya";
                        item.Description ??= "";
                        item.IconKey = FixIconKey(item.IconKey, item.Type, item.Name);
                    }
                    return list;
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[GetItemsAsync Error] {ex}");
        }

        // Hata durumunda veya veritabanı boşsa in-memory katalog döndürerek arayüzün kilitlenmesini engelle
        var fallback = GetDefaultItemCatalog();
        int fallbackId = 1;
        foreach (var item in fallback)
        {
            item.Id = fallbackId++;
        }
        return fallback;
    }

    public async Task AddItemAsync(Item item)
    {
        try
        {
            await InitAsync();
            if (_db != null && item != null)
            {
                await _db.InsertAsync(item);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[AddItemAsync Error] {ex}");
        }
    }

    public async Task UpdateItemAsync(Item item)
    {
        try
        {
            await InitAsync();
            if (_db != null && item != null)
            {
                await _db.UpdateAsync(item);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[UpdateItemAsync Error] {ex}");
        }
    }

    public async Task<List<InventoryItem>> GetInventoryItemsAsync()
    {
        var items = await GetItemsAsync();
        return items.Select(i => new InventoryItem
        {
            Id = i.Id,
            Name = i.Name,
            Description = i.Description,
            Type = i.Type,
            Price = i.Price,
            BonusStrength = i.BonusStrength,
            BonusDefense = i.BonusDefense,
            HealAmount = i.HealAmount,
            DamageAmount = i.DamageAmount,
            IsEquipped = i.IsEquipped,
            IsPurchased = i.IsPurchased,
            Quantity = i.Quantity,
            IconKey = i.IconKey
        }).ToList();
    }

    public async Task UpdateInventoryItemAsync(InventoryItem item)
    {
        await UpdateItemAsync(item);
    }
}