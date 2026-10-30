using App.Models;

namespace App.Services;

public class DungeonService : IDungeonService
{
    private readonly IGameStateService _gameStateService;
    private readonly IDatabaseService _databaseService;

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

    public DungeonService(IGameStateService gameStateService, IDatabaseService databaseService)
    {
        _gameStateService = gameStateService;
        _databaseService = databaseService;
    }

    public void ResetExpeditionResult()
    {
        ExpeditionResult = null;
        ExpeditionStatus = null;
        NotifyCombatChange();
    }

    public async Task<int> GetBombCountAsync()
    {
        var items = await _databaseService.GetItemsAsync();
        var bomb = items.FirstOrDefault(i => i.Type == ItemType.Bomb && i.IsPurchased);
        return bomb != null ? Math.Max(0, bomb.Quantity) : 0;
    }

    public async Task<int> GetPotionCountAsync()
    {
        var items = await _databaseService.GetItemsAsync();
        var potion = items.FirstOrDefault(i => i.Type == ItemType.Potion && i.IsPurchased);
        return potion != null ? Math.Max(0, potion.Quantity) : 0;
    }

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
                
                // Oyuncunun defansı hasarı azaltır
                var baseDmg = Math.Max(3, (int)(18 * scale) - (_gameStateService.TotalDefense / 2));
                var damageTaken = Math.Max(2, baseDmg + Random.Shared.Next(-2, 3));

                await _gameStateService.ApplyCombatDamageAsync(damageTaken);
                await _gameStateService.AddRewardsAsync(xpReward, goldReward, 0);

                var bonusItems = new List<string>();
                // %35 ihtimalle Erzak
                if (Random.Shared.Next(100) < 35)
                {
                    await _gameStateService.AddRewardsAsync(0, 0, 1);
                    bonusItems.Add("1 Erzak (Et)");
                }

                // %20 ihtimalle Can İksiri
                if (Random.Shared.Next(100) < 20)
                {
                    var items = await _databaseService.GetItemsAsync();
                    var potion = items.FirstOrDefault(i => i.Type == ItemType.Potion);
                    if (potion != null)
                    {
                        potion.Quantity++;
                        potion.IsPurchased = true;
                        await _databaseService.UpdateItemAsync(potion);
                        bonusItems.Add("1 Can İksiri");
                    }
                }

                // %15 ihtimalle Siyah Bomba ganimeti
                if (Random.Shared.Next(100) < 15)
                {
                    var items = await _databaseService.GetItemsAsync();
                    var bomb = items.FirstOrDefault(i => i.Type == ItemType.Bomb);
                    if (bomb != null)
                    {
                        bomb.Quantity++;
                        bomb.IsPurchased = true;
                        await _databaseService.UpdateItemAsync(bomb);
                        bonusItems.Add("1 Siyah Bomba 💣");
                    }
                }

                var bonusStr = bonusItems.Count > 0 ? $" Ekstra Bulunan: {string.Join(", ", bonusItems)}!" : "";
                ExpeditionResult = $"★ Kat {CurrentFloor} Keşfi Tamamlandı!\n+{xpReward} XP, +{goldReward} Altın kazandın! ({damageTaken} Hasar aldın).{bonusStr}";
                AddLog($"Keşif tamamlandı: +{xpReward} XP, +{goldReward} Altın.{bonusStr}");
            }
            catch (Exception ex)
            {
                ExpeditionResult = $"Keşif sırasında sorun oluştu: {ex.Message}";
            }
            finally
            {
                IsExpeditionRunning = false;
                NotifyCombatChange();
            }
        });

        return true;
    }

    public async Task<bool> StartDungeonAsync()
    {
        var hero = _gameStateService.CurrentCharacter;
        if (hero.CurrentHp <= 0 || hero.Stamina < 15 || IsExpeditionRunning)
        {
            return false;
        }

        await _gameStateService.ConsumeStaminaAsync(15);
        InCombat = true;
        IsVictory = false;
        IsDefeat = false;
        CombatLogs.Clear();

        SpawnMonsterForFloor(CurrentFloor);
        AddLog($"Zindan {CurrentFloor}. Kat'a girdin! {CurrentMonster!.Name} karşına çıktı!");

        NotifyCombatChange();
        return true;
    }

    private void SpawnMonsterForFloor(int floor)
    {
        var scale = 1.0 + (floor - 1) * 0.25;
        if (floor % 3 == 1)
        {
            CurrentMonster = new Monster
            {
                Name = $"Balçık (Kat {floor})",
                Level = floor,
                MaxHp = (int)(30 * scale),
                CurrentHp = (int)(30 * scale),
                Attack = (int)(8 * scale),
                Defense = (int)(2 * scale),
                RewardXp = (int)(25 * scale),
                RewardGold = (int)(20 * scale),
                SpriteKey = "slime"
            };
        }
        else if (floor % 3 == 2)
        {
            CurrentMonster = new Monster
            {
                Name = $"Goblin Savaşçısı (Kat {floor})",
                Level = floor,
                MaxHp = (int)(45 * scale),
                CurrentHp = (int)(45 * scale),
                Attack = (int)(13 * scale),
                Defense = (int)(4 * scale),
                RewardXp = (int)(45 * scale),
                RewardGold = (int)(35 * scale),
                SpriteKey = "goblin"
            };
        }
        else
        {
            CurrentMonster = new Monster
            {
                Name = $"İskelet Muhafız (Kat {floor})",
                Level = floor,
                MaxHp = (int)(65 * scale),
                CurrentHp = (int)(65 * scale),
                Attack = (int)(18 * scale),
                Defense = (int)(6 * scale),
                RewardXp = (int)(75 * scale),
                RewardGold = (int)(60 * scale),
                SpriteKey = "skeleton"
            };
        }
    }

    public async Task PlayerAttackAsync()
    {
        if (!InCombat || CurrentMonster == null || IsVictory || IsDefeat) return;

        // 1. Oyuncu Hamlesi
        await _gameStateService.TriggerHeroAnimationAsync("attack", 400);
        var baseDmg = _gameStateService.TotalStrength - CurrentMonster.Defense;
        var variance = Random.Shared.Next(-2, 3);
        var heroDamage = Math.Max(1, baseDmg + variance);

        CurrentMonster.CurrentHp = Math.Max(0, CurrentMonster.CurrentHp - heroDamage);

        // Alev Kılıcı Kuşanılmış mı kontrolü
        var items = await _databaseService.GetItemsAsync();
        var hasFlameSword = items.Any(i => i.Name == "Alev Kılıcı" && i.IsEquipped);
        if (hasFlameSword)
        {
            AddLog($"🔥 ALEV KILICI parıldadı! Alev saçarak {CurrentMonster.Name} canavarına {heroDamage} dev hasar verdin!");
        }
        else
        {
            AddLog($"Kılıcını savurdun! {CurrentMonster.Name} canavarına {heroDamage} hasar verdin.");
        }

        // Canavar öldü mü?
        if (CurrentMonster.CurrentHp <= 0)
        {
            InCombat = false;
            IsVictory = true;
            AddLog($"★ ZAFER! {CurrentMonster.Name} mağlup edildi!");
            AddLog($"+{CurrentMonster.RewardXp} XP ve +{CurrentMonster.RewardGold} Altın kazandın.");
            await _gameStateService.AddRewardsAsync(CurrentMonster.RewardXp, CurrentMonster.RewardGold, 0);

            // %30 ihtimalle yemek düşme şansı
            if (Random.Shared.Next(100) < 30)
            {
                AddLog("Canavardan taze et (Erzak) düştü!");
                await _gameStateService.AddRewardsAsync(0, 0, 1);
            }

            NotifyCombatChange();
            return;
        }

        // 2. Canavar Karşı Saldırısı
        await MonsterCounterAttackAsync(defenseModifier: 1.0);
    }

    public async Task PlayerDefendAsync()
    {
        if (!InCombat || CurrentMonster == null || IsVictory || IsDefeat) return;

        AddLog("Kalkanını kaldırdın ve savunma pozisyonu aldın!");
        _gameStateService.CurrentCharacter.Stamina = Math.Min(100, _gameStateService.CurrentCharacter.Stamina + 5);

        await MonsterCounterAttackAsync(defenseModifier: 0.4);
    }

    public async Task<bool> PlayerUsePotionAsync()
    {
        if (!InCombat || IsVictory || IsDefeat) return false;

        var items = await _databaseService.GetItemsAsync();
        var potion = items.FirstOrDefault(i => i.Type == ItemType.Potion && i.IsPurchased && i.Quantity > 0);
        if (potion == null)
        {
            AddLog("Çantanda Can İksiri yok!");
            NotifyCombatChange();
            return false;
        }

        // İksiri tüket
        potion.Quantity--;
        if (potion.Quantity <= 0)
        {
            potion.IsPurchased = false;
        }
        await _databaseService.UpdateItemAsync(potion);
        await _gameStateService.HealHeroAsync(potion.HealAmount > 0 ? potion.HealAmount : 50);
        AddLog($"🧪 Can İksiri içtin! +{potion.HealAmount} Can yenilendi. (Kalan: {potion.Quantity})");

        await MonsterCounterAttackAsync(defenseModifier: 0.8);
        return true;
    }

    public async Task<bool> PlayerUseBombAsync()
    {
        if (!InCombat || CurrentMonster == null || IsVictory || IsDefeat) return false;

        var items = await _databaseService.GetItemsAsync();
        var bomb = items.FirstOrDefault(i => i.Type == ItemType.Bomb && i.IsPurchased && i.Quantity > 0);
        if (bomb == null)
        {
            AddLog("Çantanda Siyah Bomba kalmadı!");
            NotifyCombatChange();
            return false;
        }

        // Bombayı tüket
        bomb.Quantity--;
        if (bomb.Quantity <= 0)
        {
            bomb.IsPurchased = false;
        }
        await _databaseService.UpdateItemAsync(bomb);

        var bombDamage = bomb.DamageAmount > 0 ? bomb.DamageAmount : 85;
        var variance = Random.Shared.Next(-5, 6);
        var finalDamage = Math.Max(10, bombDamage + variance);

        await _gameStateService.TriggerHeroAnimationAsync("attack", 500);
        CurrentMonster.CurrentHp = Math.Max(0, CurrentMonster.CurrentHp - finalDamage);
        AddLog($"💣 BOOOOM! Siyah Bombayı fırlattın! {CurrentMonster.Name} canavarına {finalDamage} BÜYÜK PATLAMA HASARI verdin!");

        // Canavar öldü mü?
        if (CurrentMonster.CurrentHp <= 0)
        {
            InCombat = false;
            IsVictory = true;
            AddLog($"★ ZAFER! {CurrentMonster.Name} patlamayla havaya uçuruldu!");
            AddLog($"+{CurrentMonster.RewardXp} XP ve +{CurrentMonster.RewardGold} Altın kazandın.");
            await _gameStateService.AddRewardsAsync(CurrentMonster.RewardXp, CurrentMonster.RewardGold, 0);

            if (Random.Shared.Next(100) < 35)
            {
                AddLog("Canavardan taze et (Erzak) düştü!");
                await _gameStateService.AddRewardsAsync(0, 0, 1);
            }

            NotifyCombatChange();
            return true;
        }

        // Canavar hayatta kaldıysa karşı saldırı
        await MonsterCounterAttackAsync(defenseModifier: 0.9);
        return true;
    }

    private async Task MonsterCounterAttackAsync(double defenseModifier)
    {
        var baseMonsterDmg = CurrentMonster!.Attack - (int)(_gameStateService.TotalDefense * defenseModifier);
        var variance = Random.Shared.Next(-1, 3);
        var monsterDamage = Math.Max(1, baseMonsterDmg + variance);

        await _gameStateService.ApplyCombatDamageAsync(monsterDamage);
        AddLog($"{CurrentMonster.Name} karşı saldırı yaptı! {monsterDamage} hasar aldın.");

        if (_gameStateService.CurrentCharacter.CurrentHp <= 0)
        {
            InCombat = false;
            IsDefeat = true;
            _gameStateService.CurrentCharacter.CurrentHp = 1; // Baygın kampa dönüş
            await _databaseService.SavePlayerStatsAsync(_gameStateService.CurrentCharacter);
            AddLog("☠ YENİLGİ! Ağır yaralandın ve kampa geri çekildin.");
        }

        NotifyCombatChange();
    }

    public Task FleeAsync()
    {
        InCombat = false;
        IsVictory = false;
        IsDefeat = false;
        AddLog("Zindandan kampa doğru geri çekildin.");
        NotifyCombatChange();
        return Task.CompletedTask;
    }

    public async Task NextFloorAsync()
    {
        CurrentFloor++;
        await StartDungeonAsync();
    }

    private void AddLog(string message)
    {
        CombatLogs.Insert(0, $"[{DateTime.Now:HH:mm:ss}] {message}");
        if (CombatLogs.Count > 12)
        {
            CombatLogs.RemoveAt(CombatLogs.Count - 1);
        }
    }

    private void NotifyCombatChange() => OnCombatChange?.Invoke();
}
