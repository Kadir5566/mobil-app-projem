using App.Models;

namespace App.Services;

public interface IDungeonService
{
    event Action? OnCombatChange;
    int CurrentFloor { get; }
    Monster? CurrentMonster { get; }
    List<string> CombatLogs { get; }
    bool InCombat { get; }
    bool IsVictory { get; }
    bool IsDefeat { get; }
    bool IsExpeditionRunning { get; }
    string? ExpeditionStatus { get; }
    string? ExpeditionResult { get; }

    Task<int> GetBombCountAsync();
    Task<int> GetPotionCountAsync();
    Task<bool> StartDungeonAsync();
    Task PlayerAttackAsync();
    Task PlayerDefendAsync();
    Task<bool> PlayerUsePotionAsync();
    Task<bool> PlayerUseBombAsync();
    Task FleeAsync();
    Task NextFloorAsync();
    Task<bool> StartExpeditionAsync();
    void ResetExpeditionResult();
}
