using App.Models;

namespace App.Services;

public interface IGameStateService
{
    event Action? OnChange;
    event Action<int>? OnLevelUp;

    PlayerStats CurrentCharacter { get; }
    int TotalStrength { get; }
    int TotalDefense { get; }
    string HeroAnimationState { get; set; }

    // Level ve XP Durumları
    int Level { get; }
    int CurrentXp { get; }
    int RequiredXp { get; }
    bool ShowLevelUpCelebration { get; }
    int LastLeveledUpTo { get; }
    void DismissLevelUpCelebration();

    Task InitializeAsync();
    Task<string> FeedHeroAsync();
    Task<string> RestHeroAsync();
    Task AddRewardsAsync(int xp, int gold, int food);
    Task AddXpAsync(int xp);
    Task ApplyCombatDamageAsync(int damage);
    Task HealHeroAsync(int amount);
    Task ConsumeStaminaAsync(int amount);
    Task RefreshStatsWithEquipmentAsync();
    Task TriggerHeroAnimationAsync(string animation, int durationMs = 800);
}
