using TMPro;
using UnityEngine;
using UnityEngine.UI;

[ExecuteAlways]
public class MenuAchievementCard : MonoBehaviour
{
    public string achievementId;
    public Image iconImage;
    public Image cardBackground;
    public Image accentImage;
    public TMP_Text titleText;
    public TMP_Text descriptionText;
    public TMP_Text rewardText;
    public TMP_Text statusText;

    void Awake()
    {
        ApplyPortraitLayout();
    }

    void OnEnable()
    {
        ApplyPortraitLayout();
    }

    void OnValidate()
    {
        ApplyPortraitLayout();
    }

    public void Apply(KnifeHitAchievementData achievement, bool unlocked)
    {
        ApplyPortraitLayout();
        gameObject.SetActive(achievement != null);
        if (achievement == null)
        {
            return;
        }

        achievementId = achievement.id;

        if (iconImage != null)
        {
            iconImage.sprite = achievement.icon;
            iconImage.color = unlocked ? Color.white : new Color(1f, 1f, 1f, 0.45f);
        }

        if (titleText != null)
        {
            titleText.text = achievement.title;
            titleText.alpha = unlocked ? 1f : 0.75f;
        }

        if (descriptionText != null)
        {
            descriptionText.text = achievement.description;
            descriptionText.alpha = unlocked ? 0.92f : 0.6f;
        }

        if (rewardText != null)
        {
            rewardText.text = "+" + achievement.rewardGold + " G";
        }

        if (statusText != null)
        {
            statusText.text = unlocked ? "Da mo khoa" : "Chua dat";
        }

        if (accentImage != null)
        {
            accentImage.color = unlocked
                ? new Color(1f, 0.82f, 0.39f, 1f)
                : new Color(0.27f, 0.39f, 0.47f, 0.9f);
        }

        if (cardBackground != null)
        {
            cardBackground.color = unlocked
                ? new Color(0.13f, 0.22f, 0.20f, 0.88f)
                : new Color(0.08f, 0.11f, 0.16f, 0.82f);
        }
    }

    public void ApplyPortraitLayout()
    {
        if (iconImage != null)
        {
            SetFixed(iconImage.rectTransform, new Vector2(0f, 0.5f), new Vector2(84f, 84f), new Vector2(68f, 0f));
        }

        if (titleText != null)
        {
            SetTopStretch(titleText.rectTransform, 132f, 196f, 24f, 30f);
            titleText.enableAutoSizing = true;
            titleText.fontSizeMin = 20f;
            titleText.fontSizeMax = 28f;
            titleText.overflowMode = TMPro.TextOverflowModes.Ellipsis;
        }

        if (descriptionText != null)
        {
            SetTopStretch(descriptionText.rectTransform, 132f, 196f, 60f, 46f);
            descriptionText.enableAutoSizing = true;
            descriptionText.fontSizeMin = 14f;
            descriptionText.fontSizeMax = 20f;
            descriptionText.overflowMode = TMPro.TextOverflowModes.Ellipsis;
        }

        if (rewardText != null)
        {
            SetFixed(rewardText.rectTransform, new Vector2(1f, 1f), new Vector2(170f, 28f), new Vector2(-96f, -32f));
        }

        if (statusText != null)
        {
            SetFixed(statusText.rectTransform, new Vector2(1f, 0f), new Vector2(170f, 26f), new Vector2(-96f, 34f));
        }
    }

    static void SetFixed(RectTransform rect, Vector2 anchor, Vector2 size, Vector2 anchoredPosition)
    {
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = anchoredPosition;
    }

    static void SetTopStretch(RectTransform rect, float left, float right, float top, float height)
    {
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(1f, 1f);
        rect.pivot = new Vector2(0.5f, 1f);
        rect.offsetMin = new Vector2(left, -top - height);
        rect.offsetMax = new Vector2(-right, -top);
    }
}
