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

            // Tabloları oluştur
            await conn.CreateTableAsync<Character>();
            await conn.CreateTableAsync<QuestItem>();
            await conn.CreateTableAsync<GameItem>();

            // 1. Karakter Kontrolü ve Tohumlama
            Character? character = null;
            try
            {
                character = await conn.Table<Character>().FirstOrDefaultAsync();
            }
            catch
            {
            }

            if (character == null)
            {
                var defaultChar = new Character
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
                    BaseStrength = 12,
                    BaseDefense = 6,
                    LastTickAt = DateTime.UtcNow
                };
                await conn.InsertAsync(defaultChar);
            }

            // 2. Görevler Kontrolü ve Tohumlama
            int questCount = 0;
            try
            {
                questCount = await conn.Table<QuestItem>().CountAsync();
            }
            catch
            {
            }

            if (questCount == 0)
            {
                var sampleQuests = new List<QuestItem>
                {
                    new() { Title = "1 Bardak Su İç", Description = "Gerçek hayatta hidrasyon çok önemli!", Difficulty = QuestDifficulty.Easy, IsCompleted = false },
                    new() { Title = "30 Dakika Odaklanarak Çalış", Description = "Telefonu bırak ve hedefine odaklan.", Difficulty = QuestDifficulty.Medium, IsCompleted = false },
                    new() { Title = "1 Saat Yürüyüş / Egzersiz Yap", Description = "Fiziksel zindeliğini koru.", Difficulty = QuestDifficulty.Hard, IsCompleted = false }
                };
                await conn.InsertAllAsync(sampleQuests);
            }

            // 3. GameItems Kontrolü ve Tohumlama
            int itemsCount = 0;
            try
            {
                itemsCount = await conn.Table<GameItem>().CountAsync();
            }
            catch
            {
            }

            if (itemsCount == 0)
            {
                var defaultCatalog = GameItemCatalog.GetDefaults();
                foreach (var item in defaultCatalog)
                {
                    item.Id = 0; // SQLite AutoIncrement sıradaki ID'yi atasın
                    await conn.InsertAsync(item);
                }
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

    public async Task<Character> GetCharacterAsync()
    {
        try
        {
            await InitAsync();
            if (_db != null)
            {
                var c = await _db.Table<Character>().FirstOrDefaultAsync();
                if (c != null) return c;
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[GetCharacterAsync Error] {ex}");
        }

        return new Character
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
            BaseStrength = 12,
            BaseDefense = 6,
            LastTickAt = DateTime.UtcNow
        };
    }

    public async Task SaveCharacterAsync(Character character)
    {
        try
        {
            await InitAsync();
            if (_db != null && character != null)
            {
                await _db.InsertOrReplaceAsync(character);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[SaveCharacterAsync Error] {ex}");
        }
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

    public async Task<List<GameItem>> GetGameItemsAsync()
    {
        try
        {
            await InitAsync();
            if (_db != null)
            {
                var list = await _db.Table<GameItem>().ToListAsync();
                if (list != null && list.Count > 0)
                {
                    foreach (var item in list)
                    {
                        item.Name ??= "Eşya";
                        item.Description ??= "";
                        item.IconKey ??= "sword";
                    }
                    return list;
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[GetGameItemsAsync Error] {ex}");
        }

        // Hata durumunda in-memory katalog döndürülür
        return GameItemCatalog.GetDefaults();
    }

    public async Task SaveGameItemAsync(GameItem item)
    {
        try
        {
            await InitAsync();
            if (_db != null && item != null)
            {
                await _db.InsertOrReplaceAsync(item);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[SaveGameItemAsync Error] {ex}");
        }
    }
}