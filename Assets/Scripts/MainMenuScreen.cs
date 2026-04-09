using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[ExecuteAlways]
public class MainMenuScreen : MonoBehaviour
{
    [Header("Header")]
    public TMP_Text goldText;
    public TMP_Text appleText;
    public TMP_Text bestStageText;
    public TMP_Text collectionText;

    [Header("Preview")]
    public Image previewImage;
    public Image previewAccent;
    public TMP_Text previewNameText;
    public TMP_Text previewDescriptionText;

    [Header("Tabs")]
    public Button storeTabButton;
    public Button achievementsTabButton;
    public Image storeTabHighlight;
    public Image achievementsTabHighlight;
    public GameObject storeSection;
    public GameObject achievementsSection;

    [Header("Actions")]
    public Button playButton;
    public Button exitButton;

    [Header("Cards")]
    public MenuStoreSkinCard[] storeCards = Array.Empty<MenuStoreSkinCard>();
    public MenuAchievementCard[] achievementCards = Array.Empty<MenuAchievementCard>();

    void Awake()
    {
        ApplyResponsiveLayout();
    }

    void OnEnable()
    {
        ApplyResponsiveLayout();
    }

    void OnValidate()
    {
        ApplyResponsiveLayout();
    }

    public void CacheCards()
    {
        storeCards = GetComponentsInChildren<MenuStoreSkinCard>(true);
        achievementCards = GetComponentsInChildren<MenuAchievementCard>(true);

        for (int i = 0; i < storeCards.Length; i++)
        {
            if (storeCards[i] != null)
            {
                storeCards[i].ApplyPortraitLayout();
            }
        }

        for (int i = 0; i < achievementCards.Length; i++)
        {
            if (achievementCards[i] != null)
            {
                achievementCards[i].ApplyPortraitLayout();
            }
        }
    }

    public void ApplyResponsiveLayout()
    {
        RectTransform previewCard = transform.Find("PreviewCard") as RectTransform;
        if (previewCard != null)
        {
            SetAnchorRect(previewCard, 0.07f, 0.56f, 0.93f, 0.76f);
        }

        RectTransform contentCard = transform.Find("ContentCard") as RectTransform;
        if (contentCard != null)
        {
            SetAnchorRect(contentCard, 0.05f, 0.14f, 0.95f, 0.54f);
        }

        RectTransform footerRow = transform.Find("Footer") as RectTransform;
        if (footerRow != null)
        {
            SetAnchorRect(footerRow, 0.05f, 0.04f, 0.95f, 0.115f);
        }

        if (previewImage != null)
        {
            SetFixed(previewImage.rectTransform, new Vector2(0.5f, 1f), new Vector2(118f, 232f), new Vector2(0f, -150f));
        }

        if (previewNameText != null)
        {
            SetFixed(previewNameText.rectTransform, new Vector2(0.5f, 0f), new Vector2(650f, 42f), new Vector2(0f, 68f));
        }

        if (previewDescriptionText != null)
        {
            SetFixed(previewDescriptionText.rectTransform, new Vector2(0.5f, 0f), new Vector2(760f, 52f), new Vector2(0f, 34f));
            previewDescriptionText.enableAutoSizing = true;
            previewDescriptionText.fontSizeMin = 18f;
            previewDescriptionText.fontSizeMax = 24f;
            previewDescriptionText.overflowMode = TextOverflowModes.Ellipsis;
        }

        if (collectionText != null)
        {
            SetFixed(collectionText.rectTransform, new Vector2(0.5f, 0f), new Vector2(660f, 28f), new Vector2(0f, 10f));
        }

        RectTransform storeSectionTransform = storeSection != null ? storeSection.GetComponent<RectTransform>() : null;
        if (storeSectionTransform != null)
        {
            SetAnchorRect(storeSectionTransform, 0.03f, 0.03f, 0.97f, 0.82f);
        }

        RectTransform achievementsSectionTransform = achievementsSection != null ? achievementsSection.GetComponent<RectTransform>() : null;
        if (achievementsSectionTransform != null)
        {
            SetAnchorRect(achievementsSectionTransform, 0.03f, 0.03f, 0.97f, 0.82f);
        }
    }

    static void SetAnchorRect(RectTransform rect, float minX, float minY, float maxX, float maxY)
    {
        rect.anchorMin = new Vector2(minX, minY);
        rect.anchorMax = new Vector2(maxX, maxY);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    static void SetFixed(RectTransform rect, Vector2 anchor, Vector2 size, Vector2 anchoredPosition)
    {
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = anchoredPosition;
    }
}
