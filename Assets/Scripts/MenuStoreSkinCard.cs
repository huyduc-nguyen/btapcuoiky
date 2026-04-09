using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[ExecuteAlways]
public class MenuStoreSkinCard : MonoBehaviour
{
    public string skinId;
    public Image artworkImage;
    public Image accentImage;
    public Image cardBackground;
    public TMP_Text nameText;
    public TMP_Text descriptionText;
    public TMP_Text priceText;
    public TMP_Text stateText;
    public TMP_Text buttonLabel;
    public Button actionButton;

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

    public void Apply(KnifeSkinData skin, bool owned, bool selected, bool canAfford, Action onPressed)
    {
        ApplyPortraitLayout();
        gameObject.SetActive(skin != null);
        if (skin == null)
        {
            return;
        }

        skinId = skin.id;

        if (artworkImage != null)
        {
            artworkImage.sprite = skin.GetPreviewSprite();
            artworkImage.color = skin.accentColor == default ? Color.white : skin.accentColor;
        }

        if (accentImage != null)
        {
            accentImage.color = skin.accentColor == default ? Color.white : skin.accentColor;
        }

        if (cardBackground != null)
        {
            Color accent = skin.accentColor == default ? Color.white : skin.accentColor;
            cardBackground.color = selected
                ? new Color(accent.r, accent.g, accent.b, 0.34f)
                : new Color(0.07f, 0.13f, 0.18f, 0.82f);
        }

        if (nameText != null)
        {
            nameText.text = skin.displayName;
        }

        if (descriptionText != null)
        {
            descriptionText.text = skin.tagline;
        }

        if (priceText != null)
        {
            priceText.text = skin.price <= 0 ? "Starter" : skin.price + " G";
        }

        if (stateText != null)
        {
            if (selected)
            {
                stateText.text = "Dang trang bi";
            }
            else if (owned)
            {
                stateText.text = "Da so huu";
            }
            else
            {
                stateText.text = canAfford ? "San sang mo khoa" : "Can them vang";
            }
        }

        if (buttonLabel != null)
        {
            if (selected)
            {
                buttonLabel.text = "Da chon";
            }
            else if (owned)
            {
                buttonLabel.text = "Trang bi";
            }
            else
            {
                buttonLabel.text = "Mua";
            }
        }

        if (actionButton == null)
        {
            return;
        }

        actionButton.onClick.RemoveAllListeners();
        actionButton.interactable = !selected && (owned || canAfford);

        if (!selected && onPressed != null)
        {
            actionButton.onClick.AddListener(() => onPressed.Invoke());
        }
    }

    public void ApplyPortraitLayout()
    {
        if (artworkImage != null)
        {
            SetFixed(artworkImage.rectTransform, new Vector2(0f, 0.5f), new Vector2(82f, 136f), new Vector2(68f, -2f));
        }

        if (nameText != null)
        {
            SetTopStretch(nameText.rectTransform, 126f, 210f, 24f, 28f);
            nameText.enableAutoSizing = true;
            nameText.fontSizeMin = 18f;
            nameText.fontSizeMax = 22f;
            nameText.overflowMode = TextOverflowModes.Ellipsis;
        }

        if (descriptionText != null)
        {
            SetTopStretch(descriptionText.rectTransform, 126f, 210f, 56f, 50f);
            descriptionText.enableAutoSizing = true;
            descriptionText.fontSizeMin = 14f;
            descriptionText.fontSizeMax = 18f;
            descriptionText.overflowMode = TextOverflowModes.Ellipsis;
        }

        if (priceText != null)
        {
            SetFixed(priceText.rectTransform, new Vector2(1f, 1f), new Vector2(170f, 26f), new Vector2(-92f, -28f));
        }

        if (stateText != null)
        {
            SetBottomStretch(stateText.rectTransform, 126f, 208f, 26f, 24f);
            stateText.enableAutoSizing = true;
            stateText.fontSizeMin = 14f;
            stateText.fontSizeMax = 18f;
            stateText.overflowMode = TextOverflowModes.Ellipsis;
        }

        if (actionButton != null)
        {
            SetFixed(actionButton.GetComponent<RectTransform>(), new Vector2(1f, 0f), new Vector2(160f, 48f), new Vector2(-92f, 30f));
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

    static void SetBottomStretch(RectTransform rect, float left, float right, float bottom, float height)
    {
        rect.anchorMin = new Vector2(0f, 0f);
        rect.anchorMax = new Vector2(1f, 0f);
        rect.pivot = new Vector2(0.5f, 0f);
        rect.offsetMin = new Vector2(left, bottom);
        rect.offsetMax = new Vector2(-right, bottom + height);
    }
}
