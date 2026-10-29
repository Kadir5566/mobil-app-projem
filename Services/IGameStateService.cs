using App.Models;

namespace App.Services;

public interface IGameStateService
{
    event Action? OnChange;
    Character CurrentCharacter { get; }
    int TotalStrength { get; }
    int TotalDefense { get; }
    string HeroAnimationState { get; set; }

    Task InitializeAsync();
    Task<string> FeedHeroAsync();
    Task<string> RestHeroAsync();
    Task AddRewardsAsync(int xp, int gold, int food);
    Task ApplyCombatDamageAsync(int damage);
    Task HealHeroAsync(int amount);
    Task ConsumeStaminaAsync(int amount);
    Task RefreshStatsWithEquipmentAsync();
    Task TriggerHeroAnimationAsync(string animation, int durationMs = 800);
}
