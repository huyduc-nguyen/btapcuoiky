using System;
using UnityEngine;

public static class KnifeHitProgress
{
    public const string FirstCutAchievementId = "first_cut";
    public const string AppleHunterAchievementId = "apple_hunter";
    public const string StageClimberAchievementId = "stage_climber";
    public const string BossBreakerAchievementId = "boss_breaker";
    public const string SkinCollectorAchievementId = "skin_collector";
    public const string KnifeLegendAchievementId = "knife_legend";

    const string GoldKey = "knifehit.gold";
    const string ApplesKey = "knifehit.apples.total";
    const string HighestStageKey = "knifehit.stage.highest";
    const string LifetimeKnifeHitsKey = "knifehit.knives.success";
    const string BossVictoriesKey = "knifehit.boss.victories";
    const string RunsStartedKey = "knifehit.runs.started";
    const string SelectedSkinKey = "knifehit.skin.selected";

    const int AppleGoldReward = 12;
    const int BaseStageGoldReward = 18;
    const int StageGoldStep = 4;
    const int BossStageBonus = 22;

    static bool _initialized;
    static KnifeHitGameDatabase _cachedDatabase;

    static readonly KnifeSkinData[] FallbackSkins =
    {
        new KnifeSkinData
        {
            id = "classic_blade",
            displayName = "Classic Blade",
            tagline = "Lua chon mac dinh cho moi cu nem gon ngot.",
            price = 0,
            accentColor = Color.white,
            unlockedByDefault = true
        },
        new KnifeSkinData
        {
            id = "steel_shadow",
            displayName = "Steel Shadow",
            tagline = "Tong mau thep lanh cho nhung pha giet chuan xac.",
            price = 140,
            accentColor = new Color(0.78f, 0.86f, 0.96f)
        },
        new KnifeSkinData
        {
            id = "ember_edge",
            displayName = "Ember Edge",
            tagline = "Sac dao nong ran voi diem nhan cam am.",
            price = 190,
            accentColor = new Color(1f, 0.73f, 0.38f)
        },
        new KnifeSkinData
        {
            id = "mint_fang",
            displayName = "Mint Fang",
            tagline = "Gam xanh mat giup giao dien tuoi va sach hon.",
            price = 240,
            accentColor = new Color(0.55f, 0.96f, 0.82f)
        },
        new KnifeSkinData
        {
            id = "midnight_carver",
            displayName = "Midnight Carver",
            tagline = "Phien ban dam chat dem cho nguoi choi thich noi bat.",
            price = 320,
            accentColor = new Color(0.48f, 0.57f, 0.76f)
        }
    };

    static readonly KnifeHitAchievementData[] FallbackAchievements =
    {
        new KnifeHitAchievementData
        {
            id = FirstCutAchievementId,
            title = "Nhat Dao",
            description = "Cam thanh cong 1 con dao vao than cay.",
            rewardGold = 25
        },
        new KnifeHitAchievementData
        {
            id = AppleHunterAchievementId,
            title = "San Tao",
            description = "Thu thap tong cong 10 qua tao.",
            rewardGold = 60
        },
        new KnifeHitAchievementData
        {
            id = StageClimberAchievementId,
            title = "Tien Xa",
            description = "Dat den stage 5.",
            rewardGold = 80
        },
        new KnifeHitAchievementData
        {
            id = BossBreakerAchievementId,
            title = "Ha Boss",
            description = "Ha guc 1 boss stage dau tien.",
            rewardGold = 110
        },
        new KnifeHitAchievementData
        {
            id = SkinCollectorAchievementId,
            title = "Nha Suu Tap",
            description = "So huu tong cong 3 skin dao.",
            rewardGold = 90
        },
        new KnifeHitAchievementData
        {
            id = KnifeLegendAchievementId,
            title = "Huyen Thoai Dao",
            description = "Cam thanh cong 75 con dao.",
            rewardGold = 140
        }
    };

    public static event Action ProgressChanged;
    public static event Action<KnifeHitAchievementData> AchievementUnlocked;

    public static void Initialize()
    {
        if (_initialized)
        {
            return;
        }

        _initialized = true;
        MigrateLegacyProgress();
        EnsureDefaultSkinUnlocked();
        NormalizeSelectedSkin();
        EvaluateAchievements();
    }

    public static KnifeHitGameDatabase GetDatabase()
    {
        if (_cachedDatabase == null)
        {
            _cachedDatabase = Resources.Load<KnifeHitGameDatabase>("KnifeHitGameDatabase");
        }

        return _cachedDatabase;
    }

    public static KnifeSkinData[] GetAllSkins()
    {
        KnifeHitGameDatabase database = GetDatabase();
        if (database != null && database.knifeSkins != null && database.knifeSkins.Length > 0)
        {
            return database.knifeSkins;
        }

        return FallbackSkins;
    }

    public static KnifeHitAchievementData[] GetAllAchievements()
    {
        KnifeHitGameDatabase database = GetDatabase();
        if (database != null && database.achievements != null && database.achievements.Length > 0)
        {
            return database.achievements;
        }

        return FallbackAchievements;
    }

    public static KnifeSkinData GetSkin(string skinId)
    {
        KnifeSkinData[] skins = GetAllSkins();
        for (int i = 0; i < skins.Length; i++)
        {
            KnifeSkinData skin = skins[i];
            if (skin != null && skin.id == skinId)
            {
                return skin;
            }
        }

        return GetDefaultSkin();
    }

    public static KnifeHitAchievementData GetAchievement(string achievementId)
    {
        KnifeHitAchievementData[] achievements = GetAllAchievements();
        for (int i = 0; i < achievements.Length; i++)
        {
            KnifeHitAchievementData achievement = achievements[i];
            if (achievement != null && achievement.id == achievementId)
            {
                return achievement;
            }
        }

        return null;
    }

    public static KnifeSkinData GetDefaultSkin()
    {
        KnifeHitGameDatabase database = GetDatabase();
        KnifeSkinData defaultSkin = database != null ? database.GetDefaultSkin() : null;
        if (defaultSkin != null)
        {
            return defaultSkin;
        }

        return FallbackSkins[0];
    }

    public static int GetGold()
    {
        Initialize();
        return PlayerPrefs.GetInt(GoldKey, 0);
    }

    public static int GetTotalApplesCollected()
    {
        Initialize();
        return PlayerPrefs.GetInt(ApplesKey, 0);
    }

    public static int GetHighestStageReached()
    {
        Initialize();
        return PlayerPrefs.GetInt(HighestStageKey, 1);
    }

    public static int GetLifetimeSuccessfulKnives()
    {
        Initialize();
        return PlayerPrefs.GetInt(LifetimeKnifeHitsKey, 0);
    }

    public static int GetBossVictories()
    {
        Initialize();
        return PlayerPrefs.GetInt(BossVictoriesKey, 0);
    }

    public static int GetRunsStarted()
    {
        Initialize();
        return PlayerPrefs.GetInt(RunsStartedKey, 0);
    }

    public static int GetUnlockedAchievementCount()
    {
        Initialize();
        KnifeHitAchievementData[] achievements = GetAllAchievements();
        int unlockedCount = 0;
        for (int i = 0; i < achievements.Length; i++)
        {
            KnifeHitAchievementData achievement = achievements[i];
            if (achievement != null && IsAchievementUnlocked(achievement.id))
            {
                unlockedCount++;
            }
        }

        return unlockedCount;
    }

    public static int GetOwnedSkinCount()
    {
        Initialize();
        KnifeSkinData[] skins = GetAllSkins();
        int ownedCount = 0;
        for (int i = 0; i < skins.Length; i++)
        {
            KnifeSkinData skin = skins[i];
            if (skin != null && IsSkinOwned(skin.id))
            {
                ownedCount++;
            }
        }

        return ownedCount;
    }

    public static string GetSelectedSkinId()
    {
        Initialize();
        return PlayerPrefs.GetString(SelectedSkinKey, GetDefaultSkin().id);
    }

    public static KnifeSkinData GetSelectedSkin()
    {
        return GetSkin(GetSelectedSkinId());
    }

    public static bool IsSkinOwned(string skinId)
    {
        Initialize();
        KnifeSkinData skin = GetSkin(skinId);
        if (skin == null)
        {
            return false;
        }

        if (skin.unlockedByDefault)
        {
            return true;
        }

        return PlayerPrefs.GetInt(GetSkinOwnedKey(skin.id), 0) == 1;
    }

    public static bool IsAchievementUnlocked(string achievementId)
    {
        Initialize();
        return PlayerPrefs.GetInt(GetAchievementUnlockedKey(achievementId), 0) == 1;
    }

    public static void AddGold(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        Initialize();
        PlayerPrefs.SetInt(GoldKey, GetGold() + amount);
        PlayerPrefs.Save();
        RaiseProgressChanged();
    }

    public static bool SpendGold(int amount)
    {
        Initialize();
        if (amount <= 0)
        {
            return true;
        }

        int currentGold = GetGold();
        if (currentGold < amount)
        {
            return false;
        }

        PlayerPrefs.SetInt(GoldKey, currentGold - amount);
        PlayerPrefs.Save();
        RaiseProgressChanged();
        return true;
    }

    public static bool TryPurchaseSkin(string skinId)
    {
        Initialize();
        KnifeSkinData skin = GetSkin(skinId);
        if (skin == null)
        {
            return false;
        }

        if (IsSkinOwned(skinId))
        {
            return true;
        }

        if (!SpendGold(skin.price))
        {
            return false;
        }

        PlayerPrefs.SetInt(GetSkinOwnedKey(skin.id), 1);
        PlayerPrefs.SetString(SelectedSkinKey, skin.id);
        PlayerPrefs.Save();
        EvaluateAchievements();
        RaiseProgressChanged();
        return true;
    }

    public static void EquipSkin(string skinId)
    {
        Initialize();
        if (!IsSkinOwned(skinId))
        {
            return;
        }

        PlayerPrefs.SetString(SelectedSkinKey, skinId);
        PlayerPrefs.Save();
        RaiseProgressChanged();
    }

    public static int RecordAppleCollected()
    {
        Initialize();
        int appleCount = GetTotalApplesCollected() + 1;
        PlayerPrefs.SetInt(ApplesKey, appleCount);
        AddGoldInternal(AppleGoldReward);
        PlayerPrefs.Save();
        EvaluateAchievements();
        RaiseProgressChanged();
        return AppleGoldReward;
    }

    public static void RecordRunStarted()
    {
        Initialize();
        PlayerPrefs.SetInt(RunsStartedKey, GetRunsStarted() + 1);
        PlayerPrefs.Save();
        RaiseProgressChanged();
    }

    public static void RecordStageVisited(int stage)
    {
        Initialize();
        if (stage > GetHighestStageReached())
        {
            PlayerPrefs.SetInt(HighestStageKey, stage);
            PlayerPrefs.Save();
            EvaluateAchievements();
            RaiseProgressChanged();
        }
    }

    public static int RecordStageCleared(int stage, bool bossStage)
    {
        Initialize();
        int reward = BaseStageGoldReward + Mathf.Max(0, stage - 1) * StageGoldStep;
        if (bossStage)
        {
            reward += BossStageBonus;
            PlayerPrefs.SetInt(BossVictoriesKey, GetBossVictories() + 1);
        }

        AddGoldInternal(reward);
        PlayerPrefs.Save();
        EvaluateAchievements();
        RaiseProgressChanged();
        return reward;
    }

    public static void RecordKnifeLanded()
    {
        Initialize();
        PlayerPrefs.SetInt(LifetimeKnifeHitsKey, GetLifetimeSuccessfulKnives() + 1);
        PlayerPrefs.Save();
        EvaluateAchievements();
        RaiseProgressChanged();
    }

    public static void ApplySelectedSkin(SpriteRenderer spriteRenderer)
    {
        Initialize();
        if (spriteRenderer == null)
        {
            return;
        }

        KnifeSkinData skin = GetSelectedSkin();
        if (skin == null)
        {
            return;
        }

        if (skin.worldSprite != null)
        {
            spriteRenderer.sprite = skin.worldSprite;
        }

        spriteRenderer.color = skin.accentColor == default ? Color.white : skin.accentColor;
    }

    static void EnsureDefaultSkinUnlocked()
    {
        KnifeSkinData defaultSkin = GetDefaultSkin();
        if (defaultSkin == null || string.IsNullOrEmpty(defaultSkin.id))
        {
            return;
        }

        PlayerPrefs.SetInt(GetSkinOwnedKey(defaultSkin.id), 1);
    }

    static void NormalizeSelectedSkin()
    {
        string selectedSkinId = PlayerPrefs.GetString(SelectedSkinKey, string.Empty);
        if (!string.IsNullOrEmpty(selectedSkinId) && IsSkinOwned(selectedSkinId))
        {
            return;
        }

        KnifeSkinData defaultSkin = GetDefaultSkin();
        if (defaultSkin != null)
        {
            PlayerPrefs.SetString(SelectedSkinKey, defaultSkin.id);
            PlayerPrefs.Save();
        }
    }

    static void EvaluateAchievements()
    {
        KnifeHitAchievementData[] achievements = GetAllAchievements();
        for (int i = 0; i < achievements.Length; i++)
        {
            KnifeHitAchievementData achievement = achievements[i];
            if (achievement == null || IsAchievementUnlocked(achievement.id))
            {
                continue;
            }

            if (!HasMetAchievementCondition(achievement.id))
            {
                continue;
            }

            UnlockAchievement(achievement);
        }
    }

    static bool HasMetAchievementCondition(string achievementId)
    {
        switch (achievementId)
        {
            case FirstCutAchievementId:
                return GetLifetimeSuccessfulKnives() >= 1;
            case AppleHunterAchievementId:
                return GetTotalApplesCollected() >= 10;
            case StageClimberAchievementId:
                return GetHighestStageReached() >= 5;
            case BossBreakerAchievementId:
                return GetBossVictories() >= 1;
            case SkinCollectorAchievementId:
                return GetOwnedSkinCount() >= 3;
            case KnifeLegendAchievementId:
                return GetLifetimeSuccessfulKnives() >= 75;
            default:
                return false;
        }
    }

    static void UnlockAchievement(KnifeHitAchievementData achievement)
    {
        if (achievement == null || string.IsNullOrEmpty(achievement.id))
        {
            return;
        }

        PlayerPrefs.SetInt(GetAchievementUnlockedKey(achievement.id), 1);
        AddGoldInternal(Mathf.Max(0, achievement.rewardGold));
        PlayerPrefs.Save();
        AchievementUnlocked?.Invoke(achievement);
    }

    static void AddGoldInternal(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        PlayerPrefs.SetInt(GoldKey, GetGold() + amount);
    }

    static void MigrateLegacyProgress()
    {
        int legacyAppleCount = 0;
        if (PlayerPrefs.HasKey("Apple"))
        {
            legacyAppleCount = Mathf.Max(legacyAppleCount, PlayerPrefs.GetInt("Apple", 0));
        }

        if (PlayerPrefs.HasKey("apple"))
        {
            legacyAppleCount = Mathf.Max(legacyAppleCount, PlayerPrefs.GetInt("apple", 0));
        }

        if (legacyAppleCount > 0 && PlayerPrefs.GetInt(ApplesKey, 0) < legacyAppleCount)
        {
            PlayerPrefs.SetInt(ApplesKey, legacyAppleCount);
        }

        if (!PlayerPrefs.HasKey(GoldKey) && legacyAppleCount > 0)
        {
            PlayerPrefs.SetInt(GoldKey, legacyAppleCount * 6);
        }

        PlayerPrefs.Save();
    }

    static string GetSkinOwnedKey(string skinId)
    {
        return "knifehit.skin.owned." + skinId;
    }

    static string GetAchievementUnlockedKey(string achievementId)
    {
        return "knifehit.achievement.unlocked." + achievementId;
    }

    static void RaiseProgressChanged()
    {
        ProgressChanged?.Invoke();
    }
}
