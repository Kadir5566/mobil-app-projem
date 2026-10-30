using App.Models;

namespace App.Services;

public class DungeonService : IDungeonService
{
    private readonly IGameStateService _gameStateService;
    private readonly IDatabaseService _databaseService;
    private readonly IItemService _itemService;

    public event Action? OnCombatChange;

    public int CurrentFloor { get; private set; } = 1;
    public Monster? CurrentMonster { get; private set; }
    public List<string> CombatLogs { get; } = new();
    public bool InCombat { get; private set; } = false;
    public bool IsVictory { get; private set; } = false;
    public bool IsDefeat { get; private set; } = false;

    // Otomatik Keşif Durumu
    public bool IsExpeditionRunning { get; private set; } = false;
    public string? ExpeditionStatus { get; private set; }
    public string? ExpeditionResult { get; private set; }

    public DungeonService(IGameStateService gameStateService, IDatabaseService databaseService, IItemService itemService)
    {
        _gameStateService = gameStateService;
        _databaseService = databaseService;
        _itemService = itemService;
    }

    public void ResetExpeditionResult()
    {
        ExpeditionResult = null;
        ExpeditionStatus = null;
        NotifyCombatChange();
    }

    public Task<int> GetBombCountAsync() => _itemService.GetBombCountAsync();
    public Task<int> GetPotionCountAsync() => _itemService.GetPotionCountAsync();

    public async Task<bool> StartExpeditionAsync()
    {
        var hero = _gameStateService.CurrentCharacter;
        if (hero.CurrentHp <= 0 || hero.Stamina < 15 || IsExpeditionRunning || InCombat)
        {
            return false;
        }

        await _gameStateService.ConsumeStaminaAsync(15);
        IsExpeditionRunning = true;
        ExpeditionResult = null;
        ExpeditionStatus = $"Kat {CurrentFloor}'e iniliyor... Meşaleler yakıldı.";
        NotifyCombatChange();

        _ = Task.Run(async () =>
        {
            try
            {
                await Task.Delay(1200);
                ExpeditionStatus = $"Kat {CurrentFloor} canavarları ile çarpışılıyor...";
                NotifyCombatChange();

                await Task.Delay(1400);
                ExpeditionStatus = "Terk edilmiş zindan sandığı açılıyor...";
                NotifyCombatChange();

                await Task.Delay(1000);

                // Ganimet ve Hasar Hesabı
                var scale = 1.0 + (CurrentFloor - 1) * 0.25;
                var xpReward = (int)(45 * scale);
                var goldReward = (int)(35 * scale);
                
                var baseDmg = Math.Max(3, (int)(18 * scale) - (_gameStateService.TotalDefense / 2));
                var damageTaken = Math.Max(2, baseDmg + Random.Shared.Next(-2, 3));

                await _gameStateService.ApplyCombatDamageAsync(damageTaken);
                await _gameStateService.AddRewardsAsync(xpReward, goldReward, 0);

                var bonusItems = new List<string>();
                if (Random.Shared.Next(100) < 35)
                {
                    await _gameStateService.AddRewardsAsync(0, 0, 1);
                    bonusItems.Add("1 Erzak (Et)");
                }

                var bonusStr = bonusItems.Count > 0 ? $" Ekstra Bulunan: {string.Join(", ", bonusItems)}!" : "";

                ExpeditionResult = $"Zindan Kat {CurrentFloor} Keşif Raporu:\n" +
                                   $"⚔ Alınan Hasar: -{damageTaken} HP\n" +
                                   $"✨ Kazanılan XP: +{xpReward} XP\n" +
                                   $"💰 Toplanan Altın: +{goldReward} G\n" +
                                   bonusStr;

                CurrentFloor++;
            }
            catch (Exception ex)
            {
                ExpeditionResult = "Keşif sırasında beklenmeyen bir sarsıntı oldu: " + ex.Message;
            }
            finally
            {
                IsExpeditionRunning = false;
                ExpeditionStatus = null;
                NotifyCombatChange();
            }
        });

        return true;
    }

    public async Task<bool> StartDungeonAsync()
    {
        var hero = _gameStateService.CurrentCharacter;
        if (hero.CurrentHp <= 0 || hero.Stamina < 15 || InCombat || IsExpeditionRunning)
        {
            return false;
        }

        await _gameStateService.ConsumeStaminaAsync(15);
        InCombat = true;
        IsVictory = false;
        IsDefeat = false;
        CombatLogs.Clear();

        SpawnMonsterForCurrentFloor();

        AddLog($"--- KAT {CurrentFloor} GİRİŞİ ---");
        AddLog($"Karanlıktan vahşi bir {CurrentMonster!.Name} çıktı!");
        NotifyCombatChange();
        return true;
    }

    private void SpawnMonsterForCurrentFloor()
    {
        var floorScale = 1.0 + (CurrentFloor - 1) * 0.3;
        var monsterType = (CurrentFloor % 3) switch
        {
            1 => ("Yeşil Slime", 45, 10, 2, "slime"),
            2 => ("Mağara Goblini", 70, 16, 5, "goblin"),
            _ => ("İskelet Muhafız", 100, 24, 8, "skeleton")
        };

        var scaledHp = (int)(monsterType.Item2 * floorScale);
        var scaledAtk = (int)(monsterType.Item3 * floorScale);
        var scaledDef = (int)(monsterType.Item4 * floorScale);

        CurrentMonster = new Monster
        {
            Name = monsterType.Item1,
            CurrentHp = scaledHp,
            MaxHp = scaledHp,
            Attack = scaledAtk,
            Defense = scaledDef,
            SpriteKey = monsterType.Item5,
            RewardXp = (int)(30 * floorScale),
            RewardGold = (int)(25 * floorScale)
        };
    }

    public async Task PlayerAttackAsync()
    {
        if (!InCombat || CurrentMonster == null || IsVictory || IsDefeat) return;

        await _gameStateService.TriggerHeroAnimationAsync("attack", 600);

        var playerDmg = Math.Max(4, _gameStateService.TotalStrength - CurrentMonster.Defense);
        var variance = Random.Shared.Next(-2, 3);
        var finalDmg = Math.Max(1, playerDmg + variance);

        CurrentMonster.CurrentHp = Math.Max(0, CurrentMonster.CurrentHp - finalDmg);
        AddLog($"⚔ Kılıcını savurdun! {CurrentMonster.Name} canavarına {finalDmg} hasar verdin.");

        if (CurrentMonster.CurrentHp <= 0)
        {
            await HandleVictoryAsync();
            return;
        }

        await MonsterTurnAsync();
    }

    public async Task PlayerDefendAsync()
    {
        if (!InCombat || CurrentMonster == null || IsVictory || IsDefeat) return;

        AddLog("🛡 Kalkanını kaldırdın ve savunma pozisyonu aldın!");
        await MonsterTurnAsync(playerDefending: true);
    }

    public async Task<bool> PlayerUsePotionAsync()
    {
        if (!InCombat || CurrentMonster == null || IsVictory || IsDefeat) return false;

        var used = await _itemService.ConsumePotionAsync();
        if (!used)
        {
            AddLog("Çantanda Can İksiri kalmadı!");
            return false;
        }

        AddLog("🧪 Şifalı Can İksiri içtin! +50 Can yenilendi.");
        await MonsterTurnAsync();
        return true;
    }

    public async Task<bool> PlayerUseBombAsync()
    {
        if (!InCombat || CurrentMonster == null || IsVictory || IsDefeat) return false;

        var used = await _itemService.ConsumeBombAsync();
        if (!used)
        {
            AddLog("Çantanda Siyah Bomba kalmadı!");
            return false;
        }

        var bombDmg = 85 + Random.Shared.Next(-5, 6);
        CurrentMonster.CurrentHp = Math.Max(0, CurrentMonster.CurrentHp - bombDmg);
        AddLog($"💣 BOOOOM! Siyah Bombayı fırlattın! {CurrentMonster.Name} canavarına {bombDmg} BÜYÜK PATLAMA HASARI!");

        if (CurrentMonster.CurrentHp <= 0)
        {
            await HandleVictoryAsync();
            return true;
        }

        await MonsterTurnAsync();
        return true;
    }

    private async Task MonsterTurnAsync(bool playerDefending = false)
    {
        if (CurrentMonster == null) return;

        await Task.Delay(400);

        var def = _gameStateService.TotalDefense;
        if (playerDefending) def = (int)(def * 1.8) + 4;

        var monsterDmg = Math.Max(3, CurrentMonster.Attack - def);
        var variance = Random.Shared.Next(-1, 2);
        var finalDmg = Math.Max(1, monsterDmg + variance);

        await _gameStateService.ApplyCombatDamageAsync(finalDmg);
        AddLog($"💥 {CurrentMonster.Name} sana saldırdı! {finalDmg} hasar aldın.");

        if (_gameStateService.CurrentCharacter.CurrentHp <= 0)
        {
            IsDefeat = true;
            InCombat = false;
            AddLog("☠ Yaraların çok ağırlaştı ve bilincini kaybettin...");
            AddLog("Zindanın çıkışına kamp ateşine sürüklendin.");
        }

        NotifyCombatChange();
    }

    private async Task HandleVictoryAsync()
    {
        if (CurrentMonster == null) return;

        IsVictory = true;
        InCombat = false;
        AddLog($"★ {CurrentMonster.Name} mağlup edildi!");

        var xp = CurrentMonster.RewardXp;
        var gold = CurrentMonster.RewardGold;
        var food = Random.Shared.Next(100) < 40 ? 1 : 0;

        await _gameStateService.AddRewardsAsync(xp, gold, food);
        AddLog($"🏆 Ganimet: +{xp} XP, +{gold} Altın" + (food > 0 ? ", +1 Erzak (Et)" : ""));

        NotifyCombatChange();
    }

    public async Task NextFloorAsync()
    {
        CurrentFloor++;
        IsVictory = false;
        IsDefeat = false;
        InCombat = false;
        CurrentMonster = null;
        CombatLogs.Clear();
        NotifyCombatChange();
        await StartDungeonAsync();
    }

    public Task FleeAsync()
    {
        InCombat = false;
        IsVictory = false;
        IsDefeat = false;
        CurrentMonster = null;
        CombatLogs.Clear();
        AddLog("🏃 Zindandan kaçtın ve güvenli kampa döndün.");
        NotifyCombatChange();
        return Task.CompletedTask;
    }

    private void AddLog(string msg)
    {
        CombatLogs.Insert(0, $"[{DateTime.Now:HH:mm:ss}] {msg}");
        if (CombatLogs.Count > 30) CombatLogs.RemoveAt(CombatLogs.Count - 1);
    }

    private void NotifyCombatChange() => OnCombatChange?.Invoke();
}