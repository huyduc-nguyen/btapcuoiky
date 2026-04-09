using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] MainMenuScreen screen;

    bool _showingStore = true;

    void Start()
    {
        KnifeHitProgress.Initialize();

        if (screen == null)
        {
            screen = FindFirstObjectByType<MainMenuScreen>(FindObjectsInactive.Include);
        }

        if (screen == null)
        {
            return;
        }

        screen.ApplyResponsiveLayout();
        screen.CacheCards();
        WireButtons();
        RefreshAll();
    }

    void OnEnable()
    {
        KnifeHitProgress.ProgressChanged += RefreshAll;
    }

    void OnDisable()
    {
        KnifeHitProgress.ProgressChanged -= RefreshAll;
    }

    public void GameStart()
    {
        SceneManager.LoadScene("GameScene");
    }

    public void GameExit()
    {
        Application.Quit();
    }

    public void ShowStore()
    {
        _showingStore = true;
        RefreshSections();
    }

    public void ShowAchievements()
    {
        _showingStore = false;
        RefreshSections();
    }

    void RefreshAll()
    {
        if (screen == null)
        {
            return;
        }

        KnifeSkinData selectedSkin = KnifeHitProgress.GetSelectedSkin();

        if (screen.goldText != null)
        {
            screen.goldText.text = KnifeHitProgress.GetGold().ToString();
        }

        if (screen.appleText != null)
        {
            screen.appleText.text = KnifeHitProgress.GetTotalApplesCollected().ToString();
        }

        if (screen.bestStageText != null)
        {
            screen.bestStageText.text = KnifeHitProgress.GetHighestStageReached().ToString();
        }

        if (screen.collectionText != null)
        {
            screen.collectionText.text = KnifeHitProgress.GetOwnedSkinCount() + "/" + KnifeHitProgress.GetAllSkins().Length
                + " skin  |  " + KnifeHitProgress.GetUnlockedAchievementCount() + "/" + KnifeHitProgress.GetAllAchievements().Length
                + " thanh tuu";
        }

        if (selectedSkin != null)
        {
            if (screen.previewImage != null)
            {
                screen.previewImage.sprite = selectedSkin.GetPreviewSprite();
                screen.previewImage.color = selectedSkin.accentColor == default ? Color.white : selectedSkin.accentColor;
            }

            if (screen.previewAccent != null)
            {
                screen.previewAccent.color = selectedSkin.accentColor == default ? Color.white : selectedSkin.accentColor;
            }

            if (screen.previewNameText != null)
            {
                screen.previewNameText.text = selectedSkin.displayName;
            }

            if (screen.previewDescriptionText != null)
            {
                screen.previewDescriptionText.text = selectedSkin.tagline;
            }
        }

        RefreshStoreCards();
        RefreshAchievementCards();
        RefreshSections();
    }

    void RefreshStoreCards()
    {
        if (screen.storeCards == null)
        {
            return;
        }

        for (int i = 0; i < screen.storeCards.Length; i++)
        {
            MenuStoreSkinCard card = screen.storeCards[i];
            if (card == null || string.IsNullOrEmpty(card.skinId))
            {
                continue;
            }

            string skinId = card.skinId;
            KnifeSkinData skin = KnifeHitProgress.GetSkin(skinId);
            bool owned = KnifeHitProgress.IsSkinOwned(skinId);
            bool selected = KnifeHitProgress.GetSelectedSkinId() == skinId;
            bool canAfford = skin != null && KnifeHitProgress.GetGold() >= skin.price;

            card.Apply(skin, owned, selected, canAfford, () => OnSkinPressed(skinId));
        }
    }

    void RefreshAchievementCards()
    {
        if (screen.achievementCards == null)
        {
            return;
        }

        for (int i = 0; i < screen.achievementCards.Length; i++)
        {
            MenuAchievementCard card = screen.achievementCards[i];
            if (card == null || string.IsNullOrEmpty(card.achievementId))
            {
                continue;
            }

            KnifeHitAchievementData achievement = KnifeHitProgress.GetAchievement(card.achievementId);
            bool unlocked = KnifeHitProgress.IsAchievementUnlocked(card.achievementId);
            card.Apply(achievement, unlocked);
        }
    }

    void RefreshSections()
    {
        if (screen.storeSection != null)
        {
            screen.storeSection.SetActive(_showingStore);
        }

        if (screen.achievementsSection != null)
        {
            screen.achievementsSection.SetActive(!_showingStore);
        }

        if (screen.storeTabHighlight != null)
        {
            screen.storeTabHighlight.color = _showingStore
                ? new Color(1f, 0.77f, 0.39f, 1f)
                : new Color(0.22f, 0.31f, 0.39f, 1f);
        }

        if (screen.achievementsTabHighlight != null)
        {
            screen.achievementsTabHighlight.color = !_showingStore
                ? new Color(1f, 0.77f, 0.39f, 1f)
                : new Color(0.22f, 0.31f, 0.39f, 1f);
        }
    }

    void OnSkinPressed(string skinId)
    {
        if (KnifeHitProgress.IsSkinOwned(skinId))
        {
            KnifeHitProgress.EquipSkin(skinId);
        }
        else
        {
            KnifeHitProgress.TryPurchaseSkin(skinId);
        }

        RefreshAll();
    }

    void WireButtons()
    {
        if (screen.playButton != null)
        {
            screen.playButton.onClick.RemoveAllListeners();
            screen.playButton.onClick.AddListener(GameStart);
        }

        if (screen.exitButton != null)
        {
            screen.exitButton.onClick.RemoveAllListeners();
            screen.exitButton.onClick.AddListener(GameExit);
        }

        if (screen.storeTabButton != null)
        {
            screen.storeTabButton.onClick.RemoveAllListeners();
            screen.storeTabButton.onClick.AddListener(ShowStore);
        }

        if (screen.achievementsTabButton != null)
        {
            screen.achievementsTabButton.onClick.RemoveAllListeners();
            screen.achievementsTabButton.onClick.AddListener(ShowAchievements);
        }
    }
}
