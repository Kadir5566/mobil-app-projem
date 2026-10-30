using App.Models;

namespace App.Services;

public class GameStateService : IGameStateService
{
    private readonly IDatabaseService _databaseService;
    public event Action? OnChange;
    public event Action<int>? OnLevelUp;

    public Character CurrentCharacter { get; private set; } = new();
    public int TotalStrength { get; private set; } = 12;
    public int TotalDefense { get; private set; } = 6;
    public string HeroAnimationState { get; set; } = "idle";

    // Level and XP Management
    public int Level => CurrentCharacter.Level;
    public int CurrentXp => CurrentCharacter.CurrentXp;
    public int RequiredXp => CurrentCharacter.RequiredXp > 0 ? CurrentCharacter.RequiredXp : CurrentCharacter.Level * 100;
    public bool ShowLevelUpCelebration { get; private set; } = false;
    public int LastLeveledUpTo { get; private set; } = 1;

    public GameStateService(IDatabaseService databaseService)
    {
        _databaseService = databaseService;
    }

    public async Task InitializeAsync()
    {
        try
        {
            CurrentCharacter = await _databaseService.GetCharacterAsync();
            
            // Time-based passive mechanics check (hunger decay and stamina regen every 15 minutes)
            var elapsed = DateTime.UtcNow - CurrentCharacter.LastTickAt;
            if (elapsed.TotalMinutes >= 15)
            {
                var intervals = (int)(elapsed.TotalMinutes / 15);
                CurrentCharacter.Hunger = Math.Max(0, CurrentCharacter.Hunger - (intervals * 5));
                CurrentCharacter.Stamina = Math.Min(100, CurrentCharacter.Stamina + (intervals * 5));
                CurrentCharacter.LastTickAt = DateTime.UtcNow;
                await _databaseService.SaveCharacterAsync(CurrentCharacter);
            }

            await RefreshStatsAsync();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[GameStateService.InitializeAsync Error] {ex}");
        }
        finally
        {
            NotifyStateChanged();
        }
    }

    public void DismissLevelUpCelebration()
    {
        ShowLevelUpCelebration = false;
        NotifyStateChanged();
    }

    public async Task<string> FeedHeroAsync()
    {
        if (CurrentCharacter.FoodCount <= 0)
        {
            return "Out of food! Complete quests on the Quest Board.";
        }

        if (CurrentCharacter.Hunger >= 100)
        {
            await TriggerHeroAnimationAsync("eat", 600);
            return "Your hero is already completely full! (Hunger: 100/100)";
        }

        CurrentCharacter.FoodCount--;
        CurrentCharacter.Hunger = Math.Min(100, CurrentCharacter.Hunger + 35);
        CurrentCharacter.CurrentHp = Math.Min(CurrentCharacter.MaxHp, CurrentCharacter.CurrentHp + 15);
        CurrentCharacter.LastTickAt = DateTime.UtcNow;

        await _databaseService.SaveCharacterAsync(CurrentCharacter);
        await TriggerHeroAnimationAsync("eat", 1000);
        NotifyStateChanged();
        return "Delicious! Your hero is fed. (+35 Hunger, +15 HP)";
    }

    public async Task<string> RestHeroAsync()
    {
        if (CurrentCharacter.Stamina >= 100 && CurrentCharacter.CurrentHp >= CurrentCharacter.MaxHp)
        {
            await TriggerHeroAnimationAsync("idle", 500);
            return "Your hero is already fully rested and energized! (100/100)";
        }

        CurrentCharacter.Stamina = Math.Min(100, CurrentCharacter.Stamina + 45);
        CurrentCharacter.CurrentHp = Math.Min(CurrentCharacter.MaxHp, CurrentCharacter.CurrentHp + 30);
        CurrentCharacter.Hunger = Math.Max(0, CurrentCharacter.Hunger - 8);
        CurrentCharacter.LastTickAt = DateTime.UtcNow;

        await _databaseService.SaveCharacterAsync(CurrentCharacter);
        await TriggerHeroAnimationAsync("idle", 600);
        NotifyStateChanged();
        return "Rested by the campfire. (+45 Stamina, +30 HP, -8 Hunger)";
    }

    public async Task AddXpAsync(int xp)
    {
        await AddRewardsAsync(xp, 0, 0);
    }

    public async Task AddRewardsAsync(int xp, int gold, int food)
    {
        CurrentCharacter.CurrentXp += xp;
        CurrentCharacter.Gold += gold;
        CurrentCharacter.FoodCount += food;

        var didLevelUp = false;
        var required = CurrentCharacter.RequiredXp > 0 ? CurrentCharacter.RequiredXp : CurrentCharacter.Level * 100;

        // Level-Up Loop
        while (CurrentCharacter.CurrentXp >= required)
        {
            CurrentCharacter.CurrentXp -= required;
            CurrentCharacter.Level++;
            CurrentCharacter.RequiredXp = CurrentCharacter.Level * 100;
            required = CurrentCharacter.RequiredXp;

            // Level-up rewards and permanent stat increases
            CurrentCharacter.MaxHp += 20;
            CurrentCharacter.CurrentHp = CurrentCharacter.MaxHp; // Full HP restore
            CurrentCharacter.BaseStrength += 4;
            CurrentCharacter.BaseDefense += 3;
            didLevelUp = true;
        }

        if (didLevelUp)
        {
            LastLeveledUpTo = CurrentCharacter.Level;
            ShowLevelUpCelebration = true;
            OnLevelUp?.Invoke(CurrentCharacter.Level);
            await TriggerHeroAnimationAsync("eat", 1500);
        }

        await _databaseService.SaveCharacterAsync(CurrentCharacter);
        await RefreshStatsAsync();
        NotifyStateChanged();
    }

    public async Task ApplyCombatDamageAsync(int damage)
    {
        CurrentCharacter.CurrentHp = Math.Max(0, CurrentCharacter.CurrentHp - damage);
        await _databaseService.SaveCharacterAsync(CurrentCharacter);
        await TriggerHeroAnimationAsync("hurt", 500);
        NotifyStateChanged();
    }

    public async Task HealHeroAsync(int amount)
    {
        CurrentCharacter.CurrentHp = Math.Min(CurrentCharacter.MaxHp, CurrentCharacter.CurrentHp + amount);
        await _databaseService.SaveCharacterAsync(CurrentCharacter);
        NotifyStateChanged();
    }

    public async Task ConsumeStaminaAsync(int amount)
    {
        CurrentCharacter.Stamina = Math.Max(0, CurrentCharacter.Stamina - amount);
        await _databaseService.SaveCharacterAsync(CurrentCharacter);
        NotifyStateChanged();
    }

    public async Task RefreshStatsAsync()
    {
        try
        {
            var items = await _databaseService.GetGameItemsAsync();
            var equippedWeapon = items.FirstOrDefault(i => i.Category == ItemCategory.Weapon && i.IsEquipped);
            var equippedArmor = items.FirstOrDefault(i => i.Category == ItemCategory.Armor && i.IsEquipped);

            var bonusStr = equippedWeapon?.BonusStrength ?? 0;
            var bonusDef = equippedArmor?.BonusDefense ?? 0;

            TotalStrength = CurrentCharacter.BaseStrength + bonusStr;
            TotalDefense = CurrentCharacter.BaseDefense + bonusDef;
        }
        catch
        {
            TotalStrength = CurrentCharacter.BaseStrength;
            TotalDefense = CurrentCharacter.BaseDefense;
        }
        finally
        {
            NotifyStateChanged();
        }
    }

    public async Task TriggerHeroAnimationAsync(string animation, int durationMs = 800)
    {
        HeroAnimationState = animation;
        NotifyStateChanged();

        _ = Task.Run(async () =>
        {
            await Task.Delay(durationMs);
            HeroAnimationState = "idle";
            NotifyStateChanged();
        });
    }

    private void NotifyStateChanged() => OnChange?.Invoke();
}
