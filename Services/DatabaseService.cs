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

            // Create tables
            await conn.CreateTableAsync<Character>();
            await conn.CreateTableAsync<QuestItem>();
            await conn.CreateTableAsync<GameItem>();

            // 1. Character check and seeding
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
                    Name = "Pixel Knight",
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

            // 2. Quests check and seeding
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
                    new() { Title = "Drink 1 Glass of Water", Description = "Staying hydrated in real life is essential!", Difficulty = QuestDifficulty.Easy, IsCompleted = false },
                    new() { Title = "Focus & Study for 30 Minutes", Description = "Put your phone down and focus on your goal.", Difficulty = QuestDifficulty.Medium, IsCompleted = false },
                    new() { Title = "Walk / Exercise for 1 Hour", Description = "Keep up your physical fitness.", Difficulty = QuestDifficulty.Hard, IsCompleted = false }
                };
                await conn.InsertAllAsync(sampleQuests);
            }

            // 3. GameItems check and seeding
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
                    item.Id = 0; // Let SQLite AutoIncrement assign the next ID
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
            Name = "Pixel Knight",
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
                        item.Name ??= "Item";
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

        // Return in-memory catalog as fallback on error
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
