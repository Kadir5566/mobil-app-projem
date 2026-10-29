using App.Models;

namespace App.Services;

public class GameStateService : IGameStateService
{
    private readonly IDatabaseService _databaseService;
    public event Action? OnChange;

    public Character CurrentCharacter { get; private set; } = new();
    public int TotalStrength { get; private set; } = 10;
    public int TotalDefense { get; private set; } = 5;
    public string HeroAnimationState { get; set; } = "idle";

    public GameStateService(IDatabaseService databaseService)
    {
        _databaseService = databaseService;
    }

    public async Task InitializeAsync()
    {
        CurrentCharacter = await _databaseService.GetCharacterAsync();
        
        // Zaman bazlı pasif mekanik kontrolü (Arka planda geçen süre)
        var elapsed = DateTime.UtcNow - CurrentCharacter.LastTickAt;
        if (elapsed.TotalMinutes >= 15)
        {
            var intervals = (int)(elapsed.TotalMinutes / 15);
            CurrentCharacter.Hunger = Math.Max(0, CurrentCharacter.Hunger - (intervals * 5));
            CurrentCharacter.Stamina = Math.Min(100, CurrentCharacter.Stamina + (intervals * 5));
            CurrentCharacter.LastTickAt = DateTime.UtcNow;
            await _databaseService.SaveCharacterAsync(CurrentCharacter);
        }

        await RefreshStatsWithEquipmentAsync();
        NotifyStateChanged();
    }

    public async Task<string> FeedHeroAsync()
    {
        if (CurrentCharacter.FoodCount <= 0)
        {
            return "Erzak kalmadı! Görev panosundan görev tamamla.";
        }

        if (CurrentCharacter.Hunger >= 100)
        {
            await TriggerHeroAnimationAsync("eat", 600);
            return "Karakter zaten tamamen tok! (Açlık: 100/100)";
        }

        CurrentCharacter.FoodCount--;
        CurrentCharacter.Hunger = Math.Min(100, CurrentCharacter.Hunger + 35);
        CurrentCharacter.CurrentHp = Math.Min(CurrentCharacter.MaxHp, CurrentCharacter.CurrentHp + 15);
        CurrentCharacter.LastTickAt = DateTime.UtcNow;

        await _databaseService.SaveCharacterAsync(CurrentCharacter);
        await TriggerHeroAnimationAsync("eat", 1000);
        NotifyStateChanged();
        return "Nefis! Karakterin karnı doydu. (+35 Açlık, +15 Can)";
    }

    public async Task<string> RestHeroAsync()
    {
        if (CurrentCharacter.Stamina >= 100 && CurrentCharacter.CurrentHp >= CurrentCharacter.MaxHp)
        {
            await TriggerHeroAnimationAsync("idle", 500);
            return "Karakter zaten tamamen dinlenmiş ve zinde! (100/100)";
        }

        CurrentCharacter.Stamina = Math.Min(100, CurrentCharacter.Stamina + 45);
        CurrentCharacter.CurrentHp = Math.Min(CurrentCharacter.MaxHp, CurrentCharacter.CurrentHp + 30);
        CurrentCharacter.Hunger = Math.Max(0, CurrentCharacter.Hunger - 8);
        CurrentCharacter.LastTickAt = DateTime.UtcNow;

        await _databaseService.SaveCharacterAsync(CurrentCharacter);
        await TriggerHeroAnimationAsync("idle", 600);
        NotifyStateChanged();
        return "Kamp ateşinde dinlendin. (+45 Enerji, +30 Can, -8 Açlık)";
    }

    public async Task AddRewardsAsync(int xp, int gold, int food)
    {
        CurrentCharacter.CurrentXp += xp;
        CurrentCharacter.Gold += gold;
        CurrentCharacter.FoodCount += food;

        // Seviye Atlama (Level Up) kontrolü
        while (CurrentCharacter.CurrentXp >= CurrentCharacter.MaxXp)
        {
            CurrentCharacter.CurrentXp -= CurrentCharacter.MaxXp;
            CurrentCharacter.Level++;
            CurrentCharacter.MaxHp += 15;
            CurrentCharacter.CurrentHp = CurrentCharacter.MaxHp;
            CurrentCharacter.BaseStrength += 3;
            CurrentCharacter.BaseDefense += 2;
        }

        await _databaseService.SaveCharacterAsync(CurrentCharacter);
        await RefreshStatsWithEquipmentAsync();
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

    public async Task RefreshStatsWithEquipmentAsync()
    {
        var items = await _databaseService.GetInventoryItemsAsync();
        var equippedItems = items.Where(i => i.IsEquipped).ToList();

        var bonusStr = equippedItems.Sum(i => i.BonusStrength);
        var bonusDef = equippedItems.Sum(i => i.BonusDefense);

        TotalStrength = CurrentCharacter.BaseStrength + bonusStr;
        TotalDefense = CurrentCharacter.BaseDefense + bonusDef;

        NotifyStateChanged();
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
