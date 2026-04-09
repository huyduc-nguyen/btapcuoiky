using System;
using UnityEngine;

[CreateAssetMenu(fileName = "KnifeHitGameDatabase", menuName = "Knife Hit/Game Database")]
public class KnifeHitGameDatabase : ScriptableObject
{
    public KnifeSkinData[] knifeSkins = Array.Empty<KnifeSkinData>();
    public KnifeHitAchievementData[] achievements = Array.Empty<KnifeHitAchievementData>();

    public KnifeSkinData GetSkin(string skinId)
    {
        if (knifeSkins == null)
        {
            return null;
        }

        for (int i = 0; i < knifeSkins.Length; i++)
        {
            KnifeSkinData skin = knifeSkins[i];
            if (skin != null && skin.id == skinId)
            {
                return skin;
            }
        }

        return null;
    }

    public KnifeHitAchievementData GetAchievement(string achievementId)
    {
        if (achievements == null)
        {
            return null;
        }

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

    public KnifeSkinData GetDefaultSkin()
    {
        if (knifeSkins == null || knifeSkins.Length == 0)
        {
            return null;
        }

        for (int i = 0; i < knifeSkins.Length; i++)
        {
            KnifeSkinData skin = knifeSkins[i];
            if (skin != null && skin.unlockedByDefault)
            {
                return skin;
            }
        }

        return knifeSkins[0];
    }
}

[Serializable]
public class KnifeSkinData
{
    public string id;
    public string displayName;

    [TextArea(2, 4)]
    public string tagline;

    public int price;
    public Sprite worldSprite;
    public Sprite previewSprite;
    public Color accentColor = Color.white;
    public bool unlockedByDefault;

    public Sprite GetPreviewSprite()
    {
        return previewSprite != null ? previewSprite : worldSprite;
    }
}

[Serializable]
public class KnifeHitAchievementData
{
    public string id;
    public string title;

    [TextArea(2, 4)]
    public string description;

    public int rewardGold;
    public Sprite icon;
}
