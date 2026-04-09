using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class KnifeHitToolsMenu
{
    const string MainMenuScenePath = "Assets/Scene/MainMenu.unity";
    const string GameScenePath = "Assets/Scene/GameScene.unity";
    const string DatabaseAssetPath = "Assets/Resources/KnifeHitGameDatabase.asset";
    const string MainMenuBuilderId = "main_menu_screen";
    const string GameHudBuilderId = "game_hud_screen";

    static readonly Color DeepNavy = new Color(0.03f, 0.08f, 0.14f, 0.95f);
    static readonly Color CardNavy = new Color(0.06f, 0.12f, 0.19f, 0.86f);
    static readonly Color SoftLine = new Color(1f, 1f, 1f, 0.08f);
    static readonly Color GoldAccent = new Color(1f, 0.78f, 0.39f, 1f);
    static readonly Color AppleAccent = new Color(0.98f, 0.33f, 0.28f, 1f);
    static readonly Color StageAccent = new Color(0.44f, 0.9f, 0.86f, 1f);
    static readonly Color TextPrimary = new Color(0.97f, 0.99f, 1f, 1f);
    static readonly Color TextMuted = new Color(0.77f, 0.84f, 0.89f, 1f);

    [MenuItem("Tools/Knife Hit/Generate Current Scene")]
    public static void GenerateCurrentScene()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
        {
            return;
        }

        KnifeHitGameDatabase database = EnsureDatabase();
        Scene activeScene = SceneManager.GetActiveScene();

        if (activeScene.path == MainMenuScenePath || activeScene.name == "MainMenu")
        {
            BuildMainMenuScene(activeScene, database);
            EditorSceneManager.SaveScene(activeScene);
            return;
        }

        if (activeScene.path == GameScenePath || activeScene.name == "GameScene")
        {
            BuildGameScene(activeScene, database);
            EditorSceneManager.SaveScene(activeScene);
            return;
        }

        EditorUtility.DisplayDialog(
            "Knife Hit Tools",
            "Mo scene MainMenu hoac GameScene roi bam lai de generator tao hierarchy dung chuan.",
            "OK");
    }

    [MenuItem("Tools/Knife Hit/Generate Main Menu Screen")]
    public static void GenerateMainMenuScreen()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
        {
            return;
        }

        KnifeHitGameDatabase database = EnsureDatabase();
        Scene scene = EditorSceneManager.OpenScene(MainMenuScenePath, OpenSceneMode.Single);
        BuildMainMenuScene(scene, database);
        EditorSceneManager.SaveScene(scene);
        EditorUtility.DisplayDialog("Knife Hit Tools", "Da generate MainMenuScreen vao scene MainMenu.", "OK");
    }

    [MenuItem("Tools/Knife Hit/Generate Game HUD")]
    public static void GenerateGameHud()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
        {
            return;
        }

        KnifeHitGameDatabase database = EnsureDatabase();
        Scene scene = EditorSceneManager.OpenScene(GameScenePath, OpenSceneMode.Single);
        BuildGameScene(scene, database);
        EditorSceneManager.SaveScene(scene);
        EditorUtility.DisplayDialog("Knife Hit Tools", "Da generate GameHudScreen vao scene GameScene.", "OK");
    }

    [MenuItem("Tools/Knife Hit/Generate All Screens")]
    public static void GenerateAllScreens()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
        {
            return;
        }

        SceneSetup[] previousSetup = EditorSceneManager.GetSceneManagerSetup();
        KnifeHitGameDatabase database = EnsureDatabase();

        try
        {
            Scene mainMenuScene = EditorSceneManager.OpenScene(MainMenuScenePath, OpenSceneMode.Single);
            BuildMainMenuScene(mainMenuScene, database);
            EditorSceneManager.SaveScene(mainMenuScene);

            Scene gameScene = EditorSceneManager.OpenScene(GameScenePath, OpenSceneMode.Single);
            BuildGameScene(gameScene, database);
            EditorSceneManager.SaveScene(gameScene);
        }
        finally
        {
            if (previousSetup != null && previousSetup.Length > 0)
            {
                EditorSceneManager.RestoreSceneManagerSetup(previousSetup);
            }
        }

        EditorUtility.DisplayDialog(
            "Knife Hit Tools",
            "Da tao xong store, achievement, hud va hierarchy cho ca MainMenu va GameScene.",
            "OK");
    }

    static KnifeHitGameDatabase EnsureDatabase()
    {
        EnsureFolder("Assets/Resources");

        KnifeHitGameDatabase database = AssetDatabase.LoadAssetAtPath<KnifeHitGameDatabase>(DatabaseAssetPath);
        if (database == null)
        {
            database = ScriptableObject.CreateInstance<KnifeHitGameDatabase>();
            AssetDatabase.CreateAsset(database, DatabaseAssetPath);
        }

        Sprite basicKnife = LoadSprite("Assets/Models/Textures/BasicKnife.png");
        Sprite steelKnife = LoadSprite("Assets/Models/Textures/KnifeIcon.png");
        Sprite apple = LoadSprite("Assets/Models/Textures/Apple.png");
        Sprite cheese = LoadSprite("Assets/Models/Textures/1.png");
        Sprite tomato = LoadSprite("Assets/Models/Textures/2.png");
        Sprite lemon = LoadSprite("Assets/Models/Textures/3.png");
        Sprite donut = LoadSprite("Assets/Models/Textures/4.png");

        database.knifeSkins = new[]
        {
            new KnifeSkinData
            {
                id = "classic_blade",
                displayName = "Classic Blade",
                tagline = "Mau dao mac dinh sang sa va rat hop voi tong mau goc.",
                price = 0,
                worldSprite = basicKnife,
                previewSprite = basicKnife,
                accentColor = Color.white,
                unlockedByDefault = true
            },
            new KnifeSkinData
            {
                id = "steel_shadow",
                displayName = "Steel Shadow",
                tagline = "Dang dao xam lanh, gon va sach cho nhung cu nem chuan xac.",
                price = 140,
                worldSprite = steelKnife,
                previewSprite = steelKnife,
                accentColor = new Color(0.82f, 0.89f, 0.98f)
            },
            new KnifeSkinData
            {
                id = "ember_edge",
                displayName = "Ember Edge",
                tagline = "Sac dao am mau vang cam de noi bat trong store.",
                price = 190,
                worldSprite = basicKnife,
                previewSprite = basicKnife,
                accentColor = new Color(1f, 0.77f, 0.42f)
            },
            new KnifeSkinData
            {
                id = "mint_fang",
                displayName = "Mint Fang",
                tagline = "Gam xanh mat phoi rat dep voi background san co.",
                price = 240,
                worldSprite = basicKnife,
                previewSprite = basicKnife,
                accentColor = new Color(0.56f, 0.98f, 0.83f)
            },
            new KnifeSkinData
            {
                id = "midnight_carver",
                displayName = "Midnight Carver",
                tagline = "Phien ban dam sac dem, sang trong va noi khoi toc nen.",
                price = 320,
                worldSprite = steelKnife,
                previewSprite = steelKnife,
                accentColor = new Color(0.5f, 0.6f, 0.83f)
            }
        };

        database.achievements = new[]
        {
            new KnifeHitAchievementData
            {
                id = KnifeHitProgress.FirstCutAchievementId,
                title = "Nhat Dao",
                description = "Cam thanh cong 1 con dao vao than cay.",
                rewardGold = 25,
                icon = steelKnife
            },
            new KnifeHitAchievementData
            {
                id = KnifeHitProgress.AppleHunterAchievementId,
                title = "San Tao",
                description = "Thu thap tong cong 10 qua tao trong suot qua trinh choi.",
                rewardGold = 60,
                icon = apple
            },
            new KnifeHitAchievementData
            {
                id = KnifeHitProgress.StageClimberAchievementId,
                title = "Tien Xa",
                description = "Mo den stage 5 de bat dau vao nhip kho hon.",
                rewardGold = 80,
                icon = cheese
            },
            new KnifeHitAchievementData
            {
                id = KnifeHitProgress.BossBreakerAchievementId,
                title = "Ha Boss",
                description = "Danh bai 1 boss stage va nhan thuong vang them.",
                rewardGold = 110,
                icon = donut
            },
            new KnifeHitAchievementData
            {
                id = KnifeHitProgress.SkinCollectorAchievementId,
                title = "Nha Suu Tap",
                description = "So huu tong cong 3 skin dao trong cua hang.",
                rewardGold = 90,
                icon = tomato
            },
            new KnifeHitAchievementData
            {
                id = KnifeHitProgress.KnifeLegendAchievementId,
                title = "Huyen Thoai Dao",
                description = "Cam thanh cong 75 con dao trong toan bo tai khoan.",
                rewardGold = 140,
                icon = lemon
            }
        };

        EditorUtility.SetDirty(database);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        return database;
    }

    static void BuildMainMenuScene(Scene scene, KnifeHitGameDatabase database)
    {
        EnsureEventSystem(scene);
        Canvas canvas = EnsureCanvas(scene);
        ConfigureCanvas(canvas);

        RemoveGeneratedRoot(scene, MainMenuBuilderId);

        SetInactive(scene, "Play");
        SetInactive(scene, "Exit");
        SetInactive(scene, "Info");
        SetInactive(scene, "ArkaPlan");

        TMP_FontAsset titleFont = LoadFont("Assets/TextMesh Pro/Examples & Extras/Resources/Fonts & Materials/Bangers SDF.asset");
        TMP_FontAsset bodyFont = LoadFont("Assets/TextMesh Pro/Examples & Extras/Resources/Fonts & Materials/Oswald Bold SDF.asset");

        GameObject root = CreateUiObject("MainMenuScreen", canvas.transform);
        Stretch(root.GetComponent<RectTransform>(), 0f, 0f, 0f, 0f);
        KnifeHitGeneratedRoot marker = root.AddComponent<KnifeHitGeneratedRoot>();
        marker.builderId = MainMenuBuilderId;
        MainMenuScreen screen = root.AddComponent<MainMenuScreen>();

        Sprite backgroundSprite = LoadSprite("Assets/Models/Textures/Background.png");
        Image backgroundImage = CreateImage(root.transform, "Background", backgroundSprite, Color.white);
        Stretch(backgroundImage.rectTransform, 0f, 0f, 0f, 0f);

        Image backgroundOverlay = CreateImage(root.transform, "Overlay", null, new Color(0.02f, 0.05f, 0.08f, 0.32f));
        Stretch(backgroundOverlay.rectTransform, 0f, 0f, 0f, 0f);

        Image decorApple = CreateImage(root.transform, "DecorApple", LoadSprite("Assets/Models/Textures/Apple.png"), new Color(1f, 1f, 1f, 0.08f));
        SetAnchor(decorApple.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(320f, 320f), new Vector2(140f, -150f));

        Image decorKnife = CreateImage(root.transform, "DecorKnife", LoadSprite("Assets/Models/Textures/BasicKnife.png"), new Color(1f, 1f, 1f, 0.06f));
        SetAnchor(decorKnife.rectTransform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(220f, 520f), new Vector2(-110f, 380f));
        decorKnife.rectTransform.localEulerAngles = new Vector3(0f, 0f, -20f);

        RectTransform headerCard = CreatePanel(root.transform, "HeaderCard", CardNavy);
        SetAnchorRect(headerCard, 0.05f, 0.79f, 0.95f, 0.95f, 0f, 0f, 0f, 0f);
        AddOutline(headerCard.gameObject, SoftLine);

        TextMeshProUGUI titleText = CreateText(headerCard, "Title", "KNIFE HIT", titleFont, 78, TextPrimary, TextAlignmentOptions.Center);
        SetAnchor(titleText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(720f, 90f), new Vector2(0f, -54f));

        TextMeshProUGUI subtitleText = CreateText(headerCard, "Subtitle", "Store skin dao, san vang va mo khoa thanh tuu ngay trong menu.", bodyFont, 28, TextMuted, TextAlignmentOptions.Center);
        SetAnchor(subtitleText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(780f, 48f), new Vector2(0f, -124f));

        RectTransform statRow = CreateUiObject("StatRow", headerCard).GetComponent<RectTransform>();
        SetAnchorRect(statRow, 0.05f, 0.08f, 0.95f, 0.42f, 0f, 0f, 0f, 0f);
        HorizontalLayoutGroup statLayout = statRow.gameObject.AddComponent<HorizontalLayoutGroup>();
        statLayout.spacing = 18;
        statLayout.childForceExpandHeight = true;
        statLayout.childForceExpandWidth = true;
        statLayout.childControlHeight = true;
        statLayout.childControlWidth = true;

        TMP_Text goldValue;
        TMP_Text appleValue;
        TMP_Text bestValue;
        CreateStatCard(statRow, "GoldCard", "Vang", LoadSprite("Assets/Models/Textures/KnifeIcon.png"), GoldAccent, bodyFont, out goldValue);
        CreateStatCard(statRow, "AppleCard", "Tao", LoadSprite("Assets/Models/Textures/Apple.png"), AppleAccent, bodyFont, out appleValue);
        CreateStatCard(statRow, "StageCard", "Best", LoadSprite("Assets/Models/Textures/BasicKnife.png"), StageAccent, bodyFont, out bestValue);

        screen.goldText = (TextMeshProUGUI)goldValue;
        screen.appleText = (TextMeshProUGUI)appleValue;
        screen.bestStageText = (TextMeshProUGUI)bestValue;

        RectTransform previewCard = CreatePanel(root.transform, "PreviewCard", new Color(0.07f, 0.11f, 0.18f, 0.88f));
        SetAnchorRect(previewCard, 0.07f, 0.55f, 0.93f, 0.76f, 0f, 0f, 0f, 0f);
        AddOutline(previewCard.gameObject, SoftLine);

        Image previewAccent = CreateImage(previewCard, "Accent", null, GoldAccent);
        SetTopBar(previewAccent.rectTransform, 8f);
        screen.previewAccent = previewAccent;

        TextMeshProUGUI previewLabel = CreateText(previewCard, "PreviewLabel", "Skin dang dung", bodyFont, 24, TextMuted, TextAlignmentOptions.Center);
        SetAnchor(previewLabel.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(420f, 36f), new Vector2(0f, -38f));

        Image previewImage = CreateImage(previewCard, "PreviewImage", null, Color.white);
        SetAnchor(previewImage.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(124f, 244f), new Vector2(0f, -150f));
        screen.previewImage = previewImage;

        TextMeshProUGUI previewName = CreateText(previewCard, "PreviewName", "Classic Blade", bodyFont, 36, TextPrimary, TextAlignmentOptions.Center);
        SetAnchor(previewName.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(680f, 44f), new Vector2(0f, 72f));
        screen.previewNameText = previewName;

        TextMeshProUGUI previewDescription = CreateText(previewCard, "PreviewDescription", "Lua chon mac dinh cho moi cu nem gon ngot.", bodyFont, 24, TextMuted, TextAlignmentOptions.Center);
        SetAnchor(previewDescription.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(760f, 56f), new Vector2(0f, 34f));
        screen.previewDescriptionText = previewDescription;

        TextMeshProUGUI collectionText = CreateText(previewCard, "CollectionText", "0/0 skin  |  0/0 thanh tuu", bodyFont, 22, new Color(0.9f, 0.94f, 0.98f, 0.9f), TextAlignmentOptions.Center);
        SetAnchor(collectionText.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(660f, 32f), new Vector2(0f, 12f));
        screen.collectionText = collectionText;

        RectTransform contentCard = CreatePanel(root.transform, "ContentCard", new Color(0.04f, 0.08f, 0.14f, 0.9f));
        SetAnchorRect(contentCard, 0.05f, 0.14f, 0.95f, 0.51f, 0f, 0f, 0f, 0f);
        AddOutline(contentCard.gameObject, SoftLine);

        RectTransform tabRow = CreateUiObject("Tabs", contentCard).GetComponent<RectTransform>();
        SetAnchorRect(tabRow, 0.03f, 0.84f, 0.97f, 0.98f, 0f, 0f, 0f, 0f);
        HorizontalLayoutGroup tabLayout = tabRow.gameObject.AddComponent<HorizontalLayoutGroup>();
        tabLayout.spacing = 16;
        tabLayout.childForceExpandWidth = true;
        tabLayout.childForceExpandHeight = true;
        tabLayout.childControlWidth = true;
        tabLayout.childControlHeight = true;

        TextMeshProUGUI storeTabLabel;
        Button storeButton = CreateButton(tabRow, "StoreTab", "Cua Hang", bodyFont, new Color(0.22f, 0.31f, 0.39f, 1f), TextPrimary, out storeTabLabel);
        TextMeshProUGUI achievementTabLabel;
        Button achievementButton = CreateButton(tabRow, "AchievementTab", "Thanh Tuu", bodyFont, new Color(0.22f, 0.31f, 0.39f, 1f), TextPrimary, out achievementTabLabel);
        screen.storeTabButton = storeButton;
        screen.achievementsTabButton = achievementButton;
        screen.storeTabHighlight = storeButton.GetComponent<Image>();
        screen.achievementsTabHighlight = achievementButton.GetComponent<Image>();

        RectTransform storeSection = CreateUiObject("StoreSection", contentCard).GetComponent<RectTransform>();
        SetAnchorRect(storeSection, 0.03f, 0.03f, 0.97f, 0.82f, 0f, 0f, 0f, 0f);
        screen.storeSection = storeSection.gameObject;

        RectTransform achievementSection = CreateUiObject("AchievementsSection", contentCard).GetComponent<RectTransform>();
        SetAnchorRect(achievementSection, 0.03f, 0.03f, 0.97f, 0.82f, 0f, 0f, 0f, 0f);
        achievementSection.gameObject.SetActive(false);
        screen.achievementsSection = achievementSection.gameObject;

        List<MenuStoreSkinCard> storeCards = BuildStoreSection(storeSection, database, titleFont, bodyFont);
        List<MenuAchievementCard> achievementCards = BuildAchievementSection(achievementSection, database, bodyFont);
        screen.storeCards = storeCards.ToArray();
        screen.achievementCards = achievementCards.ToArray();

        RectTransform footerRow = CreateUiObject("Footer", root.transform).GetComponent<RectTransform>();
        SetAnchorRect(footerRow, 0.05f, 0.04f, 0.95f, 0.11f, 0f, 0f, 0f, 0f);
        HorizontalLayoutGroup footerLayout = footerRow.gameObject.AddComponent<HorizontalLayoutGroup>();
        footerLayout.spacing = 18;
        footerLayout.childForceExpandWidth = true;
        footerLayout.childForceExpandHeight = true;
        footerLayout.childControlWidth = true;
        footerLayout.childControlHeight = true;

        TextMeshProUGUI playLabel;
        Button playButton = CreateButton(footerRow, "PlayButton", "Choi Ngay", titleFont, GoldAccent, DeepNavy, out playLabel);
        playLabel.fontSize = 36;
        screen.playButton = playButton;

        TextMeshProUGUI exitLabel;
        Button exitButton = CreateButton(footerRow, "ExitButton", "Thoat", bodyFont, new Color(0.18f, 0.24f, 0.31f, 1f), TextPrimary, out exitLabel);
        exitLabel.fontSize = 30;
        screen.exitButton = exitButton;

        MainMenu menu = FindComponentInScene<MainMenu>(scene);
        if (menu == null)
        {
            GameObject manager = new GameObject("MenuManager");
            SceneManager.MoveGameObjectToScene(manager, scene);
            menu = manager.AddComponent<MainMenu>();
        }

        SerializedObject serializedMenu = new SerializedObject(menu);
        serializedMenu.FindProperty("screen").objectReferenceValue = screen;
        serializedMenu.ApplyModifiedPropertiesWithoutUndo();

        EditorUtility.SetDirty(menu);
        EditorUtility.SetDirty(screen);
        EditorSceneManager.MarkSceneDirty(scene);
    }

    static void BuildGameScene(Scene scene, KnifeHitGameDatabase database)
    {
        EnsureEventSystem(scene);
        Canvas canvas = EnsureCanvas(scene);
        ConfigureCanvas(canvas);

        RemoveGeneratedRoot(scene, GameHudBuilderId);

        SetInactive(scene, "InGamePanel");
        SetInactive(scene, "GameOver");

        TMP_FontAsset titleFont = LoadFont("Assets/TextMesh Pro/Examples & Extras/Resources/Fonts & Materials/Bangers SDF.asset");
        TMP_FontAsset bodyFont = LoadFont("Assets/TextMesh Pro/Examples & Extras/Resources/Fonts & Materials/Oswald Bold SDF.asset");

        GameObject root = CreateUiObject("GameHudScreen", canvas.transform);
        Stretch(root.GetComponent<RectTransform>(), 0f, 0f, 0f, 0f);
        KnifeHitGeneratedRoot marker = root.AddComponent<KnifeHitGeneratedRoot>();
        marker.builderId = GameHudBuilderId;

        RectTransform inGamePanel = CreateUiObject("InGamePanel", root.transform).GetComponent<RectTransform>();
        Stretch(inGamePanel, 0f, 0f, 0f, 0f);

        RectTransform topBar = CreatePanel(inGamePanel, "TopBar", new Color(0.04f, 0.08f, 0.13f, 0.84f));
        SetAnchorRect(topBar, 0.04f, 0.9f, 0.96f, 0.98f, 0f, 0f, 0f, 0f);
        AddOutline(topBar.gameObject, SoftLine);

        HorizontalLayoutGroup topLayout = topBar.gameObject.AddComponent<HorizontalLayoutGroup>();
        topLayout.spacing = 16;
        topLayout.padding = new RectOffset(18, 18, 16, 16);
        topLayout.childForceExpandWidth = true;
        topLayout.childForceExpandHeight = true;
        topLayout.childControlWidth = true;
        topLayout.childControlHeight = true;

        TMP_Text knifeValue;
        TMP_Text stageValue;
        TMP_Text goldValue;
        TMP_Text appleValue;
        CreateStatCard(topBar, "KnifeCountCard", "Hits", LoadSprite("Assets/Models/Textures/KnifeIcon.png"), GoldAccent, bodyFont, out knifeValue);
        CreateStatCard(topBar, "StageCard", "Stage", LoadSprite("Assets/Models/Textures/BasicKnife.png"), StageAccent, bodyFont, out stageValue);
        CreateStatCard(topBar, "GoldCard", "Gold", LoadSprite("Assets/Models/Textures/1.png"), GoldAccent, bodyFont, out goldValue);
        CreateStatCard(topBar, "AppleCard", "Apple", LoadSprite("Assets/Models/Textures/Apple.png"), AppleAccent, bodyFont, out appleValue);

        TMP_Text rewardText = CreateText(inGamePanel, "HudRewardText", string.Empty, bodyFont, 26, GoldAccent, TextAlignmentOptions.Center);
        SetAnchor(rewardText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(360f, 36f), new Vector2(0f, -172f));

        RectTransform iconPanel = CreatePanel(inGamePanel, "KnifeIconPanel", new Color(0.05f, 0.1f, 0.16f, 0.82f));
        SetAnchorRect(iconPanel, 0.865f, 0.26f, 0.95f, 0.74f, 0f, 0f, 0f, 0f);
        AddOutline(iconPanel.gameObject, SoftLine);
        VerticalLayoutGroup iconLayout = iconPanel.gameObject.AddComponent<VerticalLayoutGroup>();
        iconLayout.spacing = 14;
        iconLayout.padding = new RectOffset(0, 0, 20, 20);
        iconLayout.childAlignment = TextAnchor.UpperCenter;
        iconLayout.childForceExpandWidth = false;
        iconLayout.childForceExpandHeight = false;
        iconLayout.childControlHeight = true;
        iconLayout.childControlWidth = true;

        RectTransform toastRoot = CreatePanel(inGamePanel, "AchievementToast", new Color(0.06f, 0.13f, 0.19f, 0.94f));
        SetAnchor(toastRoot, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(540f, 120f), new Vector2(0f, -230f));
        AddOutline(toastRoot.gameObject, new Color(1f, 0.85f, 0.45f, 0.35f));
        CanvasGroup toastCanvas = toastRoot.gameObject.AddComponent<CanvasGroup>();

        Image toastIcon = CreateImage(toastRoot, "Icon", LoadSprite("Assets/Models/Textures/KnifeIcon.png"), Color.white);
        SetAnchor(toastIcon.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(74f, 74f), new Vector2(58f, 0f));

        TextMeshProUGUI toastTitle = CreateText(toastRoot, "Title", "Thanh tuu moi", titleFont, 30, TextPrimary, TextAlignmentOptions.Left);
        SetAnchor(toastTitle.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(-140f, 36f), new Vector2(108f, -26f));

        TextMeshProUGUI toastDescription = CreateText(toastRoot, "Description", string.Empty, bodyFont, 24, TextMuted, TextAlignmentOptions.Left);
        SetAnchor(toastDescription.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(-140f, -62f), new Vector2(108f, -20f));

        AchievementToastPresenter achievementToast = toastRoot.gameObject.AddComponent<AchievementToastPresenter>();
        achievementToast.canvasGroup = toastCanvas;
        achievementToast.iconImage = toastIcon;
        achievementToast.titleText = toastTitle;
        achievementToast.descriptionText = toastDescription;

        RectTransform gameOver = CreateUiObject("GameOver", root.transform).GetComponent<RectTransform>();
        Stretch(gameOver, 0f, 0f, 0f, 0f);
        gameOver.gameObject.SetActive(false);

        RectTransform dimmer = CreatePanel(gameOver, "Dimmer", new Color(0.01f, 0.02f, 0.05f, 0.72f));
        Stretch(dimmer, 0f, 0f, 0f, 0f);

        RectTransform resultCard = CreatePanel(gameOver, "ResultCard", new Color(0.06f, 0.11f, 0.17f, 0.96f));
        SetAnchorRect(resultCard, 0.1f, 0.28f, 0.9f, 0.72f, 0f, 0f, 0f, 0f);
        AddOutline(resultCard.gameObject, new Color(1f, 1f, 1f, 0.1f));

        TextMeshProUGUI overTitle = CreateText(resultCard, "Title", "RUN FINISHED", titleFont, 58, TextPrimary, TextAlignmentOptions.Center);
        SetAnchor(overTitle.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(520f, 70f), new Vector2(0f, -58f));

        TextMeshProUGUI scoreText = CreateText(resultCard, "ScoreText", "Score 0", bodyFont, 34, TextPrimary, TextAlignmentOptions.Center);
        SetAnchor(scoreText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(420f, 44f), new Vector2(0f, -142f));

        TextMeshProUGUI goldSummary = CreateText(resultCard, "GoldSummary", "Gold 0", bodyFont, 30, GoldAccent, TextAlignmentOptions.Center);
        SetAnchor(goldSummary.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(420f, 40f), new Vector2(0f, -198f));

        TextMeshProUGUI stageSummary = CreateText(resultCard, "BestStageSummary", "Best 1", bodyFont, 28, TextMuted, TextAlignmentOptions.Center);
        SetAnchor(stageSummary.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(420f, 38f), new Vector2(0f, -246f));

        TextMeshProUGUI metaSummary = CreateText(resultCard, "MetaSummary", "Runs 0", bodyFont, 26, TextMuted, TextAlignmentOptions.Center);
        SetAnchor(metaSummary.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(420f, 34f), new Vector2(0f, -292f));

        RectTransform buttonRow = CreateUiObject("Buttons", resultCard).GetComponent<RectTransform>();
        SetAnchorRect(buttonRow, 0.08f, 0.08f, 0.92f, 0.26f, 0f, 0f, 0f, 0f);
        HorizontalLayoutGroup gameOverButtons = buttonRow.gameObject.AddComponent<HorizontalLayoutGroup>();
        gameOverButtons.spacing = 18;
        gameOverButtons.childForceExpandWidth = true;
        gameOverButtons.childForceExpandHeight = true;
        gameOverButtons.childControlWidth = true;
        gameOverButtons.childControlHeight = true;

        TextMeshProUGUI restartLabel;
        Button restartButton = CreateButton(buttonRow, "Restart", "Choi Lai", titleFont, GoldAccent, DeepNavy, out restartLabel);
        restartLabel.fontSize = 34;

        TextMeshProUGUI menuLabel;
        Button mainMenuButton = CreateButton(buttonRow, "MainMenu", "Ve Menu", bodyFont, new Color(0.18f, 0.24f, 0.31f, 1f), TextPrimary, out menuLabel);
        menuLabel.fontSize = 28;

        Process process = FindComponentInScene<Process>(scene);
        if (process == null)
        {
            EditorUtility.DisplayDialog("Knife Hit Tools", "Khong tim thay object Process trong GameScene de gan ref.", "OK");
            return;
        }

        process.knifeCountTextModern = (TextMeshProUGUI)knifeValue;
        process.stageTextModern = (TextMeshProUGUI)stageValue;
        process.goldCountText = (TextMeshProUGUI)goldValue;
        process.appleCountText = (TextMeshProUGUI)appleValue;
        process.hudRewardText = (TextMeshProUGUI)rewardText;
        process.iconpanel = iconPanel.gameObject;
        process.ingamepanel = inGamePanel.gameObject;
        process.gameoverpanel = gameOver.gameObject;
        process.scoreText = scoreText;
        process.gameOverGoldText = goldSummary;
        process.gameOverStageText = stageSummary;
        process.gameOverMetaText = metaSummary;
        process.restartButton = restartButton;
        process.mainMenuButton = mainMenuButton;
        process.achievementToast = achievementToast;

        EditorUtility.SetDirty(process);
        EditorSceneManager.MarkSceneDirty(scene);
    }

    static List<MenuStoreSkinCard> BuildStoreSection(RectTransform parent, KnifeHitGameDatabase database, TMP_FontAsset titleFont, TMP_FontAsset bodyFont)
    {
        List<MenuStoreSkinCard> cards = new List<MenuStoreSkinCard>();

        ScrollRect scrollRect = CreateScrollRect(parent, "StoreScroll", out RectTransform viewport, out RectTransform content);
        Stretch(scrollRect.GetComponent<RectTransform>(), 0f, 0f, 0f, 0f);

        VerticalLayoutGroup layout = content.gameObject.AddComponent<VerticalLayoutGroup>();
        layout.spacing = 16;
        layout.padding = new RectOffset(8, 8, 8, 8);
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;

        ContentSizeFitter fitter = content.gameObject.AddComponent<ContentSizeFitter>();
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        for (int i = 0; i < database.knifeSkins.Length; i++)
        {
            KnifeSkinData skin = database.knifeSkins[i];
            RectTransform cardRoot = CreatePanel(content, skin.displayName + "Card", new Color(0.07f, 0.13f, 0.2f, 0.92f));
            AddOutline(cardRoot.gameObject, SoftLine);
            LayoutElement layoutElement = cardRoot.gameObject.AddComponent<LayoutElement>();
            layoutElement.preferredHeight = 186f;

            MenuStoreSkinCard card = cardRoot.gameObject.AddComponent<MenuStoreSkinCard>();
            card.skinId = skin.id;

            Image accent = CreateImage(cardRoot, "Accent", null, skin.accentColor);
            SetTopBar(accent.rectTransform, 8f);
            card.accentImage = accent;
            card.cardBackground = cardRoot.GetComponent<Image>();

            Image artwork = CreateImage(cardRoot, "Artwork", skin.GetPreviewSprite(), skin.accentColor == default ? Color.white : skin.accentColor);
            SetAnchor(artwork.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(86f, 140f), new Vector2(72f, -2f));
            card.artworkImage = artwork;

            TextMeshProUGUI nameText = CreateText(cardRoot, "Name", skin.displayName, bodyFont, 22, TextPrimary, TextAlignmentOptions.Left);
            SetTopStretch(nameText.rectTransform, 126f, 210f, 24f, 28f);
            card.nameText = nameText;

            TextMeshProUGUI descriptionText = CreateText(cardRoot, "Description", skin.tagline, bodyFont, 18, TextMuted, TextAlignmentOptions.TopLeft);
            SetTopStretch(descriptionText.rectTransform, 126f, 210f, 56f, 50f);
            card.descriptionText = descriptionText;

            TextMeshProUGUI priceText = CreateText(cardRoot, "Price", skin.price <= 0 ? "Starter" : skin.price + " G", bodyFont, 20, GoldAccent, TextAlignmentOptions.Right);
            SetAnchor(priceText.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(180f, 28f), new Vector2(-102f, -28f));
            card.priceText = priceText;

            TextMeshProUGUI stateText = CreateText(cardRoot, "State", "Chua mo khoa", bodyFont, 18, TextMuted, TextAlignmentOptions.Left);
            SetBottomStretch(stateText.rectTransform, 126f, 208f, 26f, 24f);
            card.stateText = stateText;

            TextMeshProUGUI buttonLabel;
            Button actionButton = CreateButton(cardRoot, "Action", "Mua", titleFont, new Color(0.97f, 0.69f, 0.27f, 1f), DeepNavy, out buttonLabel);
            SetAnchor(actionButton.GetComponent<RectTransform>(), new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(170f, 50f), new Vector2(-104f, 34f));
            buttonLabel.fontSize = 24;
            card.buttonLabel = buttonLabel;
            card.actionButton = actionButton;

            cards.Add(card);
        }

        return cards;
    }

    static List<MenuAchievementCard> BuildAchievementSection(RectTransform parent, KnifeHitGameDatabase database, TMP_FontAsset bodyFont)
    {
        List<MenuAchievementCard> cards = new List<MenuAchievementCard>();

        ScrollRect scrollRect = CreateScrollRect(parent, "AchievementScroll", out RectTransform viewport, out RectTransform content);
        Stretch(scrollRect.GetComponent<RectTransform>(), 0f, 0f, 0f, 0f);

        VerticalLayoutGroup layout = content.gameObject.AddComponent<VerticalLayoutGroup>();
        layout.spacing = 16;
        layout.padding = new RectOffset(8, 8, 8, 8);
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;

        ContentSizeFitter fitter = content.gameObject.AddComponent<ContentSizeFitter>();
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        for (int i = 0; i < database.achievements.Length; i++)
        {
            KnifeHitAchievementData achievement = database.achievements[i];
            RectTransform cardRoot = CreatePanel(content, achievement.title + "Card", new Color(0.08f, 0.11f, 0.17f, 0.9f));
            AddOutline(cardRoot.gameObject, SoftLine);

            LayoutElement layoutElement = cardRoot.gameObject.AddComponent<LayoutElement>();
            layoutElement.preferredHeight = 152f;

            MenuAchievementCard card = cardRoot.gameObject.AddComponent<MenuAchievementCard>();
            card.achievementId = achievement.id;
            card.cardBackground = cardRoot.GetComponent<Image>();

            Image accent = CreateImage(cardRoot, "Accent", null, new Color(0.25f, 0.38f, 0.46f, 1f));
            SetTopBar(accent.rectTransform, 6f);
            card.accentImage = accent;

            Image icon = CreateImage(cardRoot, "Icon", achievement.icon, Color.white);
            SetAnchor(icon.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(92f, 92f), new Vector2(74f, 0f));
            card.iconImage = icon;

            TextMeshProUGUI title = CreateText(cardRoot, "Title", achievement.title, bodyFont, 28, TextPrimary, TextAlignmentOptions.Left);
            SetTopStretch(title.rectTransform, 132f, 196f, 24f, 30f);
            card.titleText = title;

            TextMeshProUGUI description = CreateText(cardRoot, "Description", achievement.description, bodyFont, 20, TextMuted, TextAlignmentOptions.TopLeft);
            SetTopStretch(description.rectTransform, 132f, 196f, 60f, 46f);
            card.descriptionText = description;

            TextMeshProUGUI reward = CreateText(cardRoot, "Reward", "+" + achievement.rewardGold + " G", bodyFont, 24, GoldAccent, TextAlignmentOptions.Right);
            SetAnchor(reward.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(180f, 30f), new Vector2(-100f, -34f));
            card.rewardText = reward;

            TextMeshProUGUI status = CreateText(cardRoot, "Status", "Chua dat", bodyFont, 21, TextMuted, TextAlignmentOptions.Right);
            SetAnchor(status.rectTransform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(180f, 30f), new Vector2(-100f, 34f));
            card.statusText = status;

            cards.Add(card);
        }

        return cards;
    }

    static ScrollRect CreateScrollRect(Transform parent, string name, out RectTransform viewport, out RectTransform content)
    {
        GameObject scrollObject = CreateUiObject(name, parent);
        ScrollRect scrollRect = scrollObject.AddComponent<ScrollRect>();
        scrollRect.horizontal = false;
        scrollRect.vertical = true;
        scrollRect.movementType = ScrollRect.MovementType.Clamped;

        viewport = CreateUiObject("Viewport", scrollObject.transform).GetComponent<RectTransform>();
        Stretch(viewport, 0f, 0f, 0f, 0f);
        Image viewportImage = viewport.gameObject.AddComponent<Image>();
        viewportImage.color = new Color(1f, 1f, 1f, 0.01f);
        Mask mask = viewport.gameObject.AddComponent<Mask>();
        mask.showMaskGraphic = false;

        content = CreateUiObject("Content", viewport).GetComponent<RectTransform>();
        content.anchorMin = new Vector2(0f, 1f);
        content.anchorMax = new Vector2(1f, 1f);
        content.pivot = new Vector2(0.5f, 1f);
        content.anchoredPosition = Vector2.zero;
        content.sizeDelta = Vector2.zero;

        scrollRect.viewport = viewport;
        scrollRect.content = content;

        return scrollRect;
    }

    static void CreateStatCard(Transform parent, string name, string label, Sprite icon, Color accent, TMP_FontAsset font, out TMP_Text valueText)
    {
        RectTransform card = CreatePanel(parent, name, new Color(0.08f, 0.13f, 0.2f, 0.96f));
        LayoutElement layoutElement = card.gameObject.AddComponent<LayoutElement>();
        layoutElement.preferredHeight = 110f;
        AddOutline(card.gameObject, SoftLine);

        HorizontalLayoutGroup layout = card.gameObject.AddComponent<HorizontalLayoutGroup>();
        layout.padding = new RectOffset(18, 18, 14, 14);
        layout.spacing = 14;
        layout.childAlignment = TextAnchor.MiddleLeft;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = true;
        layout.childControlWidth = false;
        layout.childControlHeight = true;

        Image iconImage = CreateImage(card, "Icon", icon, accent);
        LayoutElement iconLayout = iconImage.gameObject.AddComponent<LayoutElement>();
        iconLayout.preferredWidth = 42f;
        iconLayout.preferredHeight = 42f;

        RectTransform textColumn = CreateUiObject("TextColumn", card).GetComponent<RectTransform>();
        VerticalLayoutGroup textLayout = textColumn.gameObject.AddComponent<VerticalLayoutGroup>();
        textLayout.spacing = 4;
        textLayout.childAlignment = TextAnchor.MiddleLeft;
        textLayout.childForceExpandWidth = true;
        textLayout.childForceExpandHeight = false;
        textLayout.childControlWidth = true;
        textLayout.childControlHeight = false;

        CreateText(textColumn, "Label", label, font, 18, TextMuted, TextAlignmentOptions.Left);
        valueText = CreateText(textColumn, "Value", "0", font, 26, TextPrimary, TextAlignmentOptions.Left);
    }

    static Button CreateButton(Transform parent, string name, string label, TMP_FontAsset font, Color backgroundColor, Color textColor, out TextMeshProUGUI labelText)
    {
        RectTransform buttonRoot = CreatePanel(parent, name, backgroundColor);
        Button button = buttonRoot.gameObject.AddComponent<Button>();
        AddOutline(buttonRoot.gameObject, new Color(1f, 1f, 1f, 0.08f));

        ColorBlock colors = button.colors;
        colors.normalColor = backgroundColor;
        colors.highlightedColor = backgroundColor * 1.06f;
        colors.pressedColor = backgroundColor * 0.92f;
        colors.selectedColor = backgroundColor;
        colors.disabledColor = new Color(backgroundColor.r, backgroundColor.g, backgroundColor.b, 0.55f);
        button.colors = colors;

        labelText = CreateText(buttonRoot, "Label", label, font, 28, textColor, TextAlignmentOptions.Center);
        Stretch(labelText.rectTransform, 0f, 0f, 0f, 0f);
        return button;
    }

    static Canvas EnsureCanvas(Scene scene)
    {
        Canvas canvas = FindComponentInScene<Canvas>(scene);
        if (canvas != null)
        {
            return canvas;
        }

        GameObject canvasObject = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        SceneManager.MoveGameObjectToScene(canvasObject, scene);
        canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        return canvas;
    }

    static void ConfigureCanvas(Canvas canvas)
    {
        CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();
        if (scaler == null)
        {
            scaler = canvas.gameObject.AddComponent<CanvasScaler>();
        }

        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080f, 1920f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        if (canvas.GetComponent<GraphicRaycaster>() == null)
        {
            canvas.gameObject.AddComponent<GraphicRaycaster>();
        }
    }

    static void EnsureEventSystem(Scene scene)
    {
        EventSystem existingSystem = FindComponentInScene<EventSystem>(scene);
        if (existingSystem != null)
        {
            return;
        }

        GameObject systemObject = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        SceneManager.MoveGameObjectToScene(systemObject, scene);
    }

    static void RemoveGeneratedRoot(Scene scene, string builderId)
    {
        KnifeHitGeneratedRoot[] generatedRoots = FindComponentsInScene<KnifeHitGeneratedRoot>(scene);
        for (int i = 0; i < generatedRoots.Length; i++)
        {
            KnifeHitGeneratedRoot generatedRoot = generatedRoots[i];
            if (generatedRoot != null && generatedRoot.builderId == builderId)
            {
                Object.DestroyImmediate(generatedRoot.gameObject);
            }
        }
    }

    static void SetInactive(Scene scene, string objectName)
    {
        GameObject target = FindObjectInScene(scene, objectName);
        if (target != null)
        {
            target.SetActive(false);
        }
    }

    static GameObject FindObjectInScene(Scene scene, string objectName)
    {
        GameObject[] roots = scene.GetRootGameObjects();
        for (int i = 0; i < roots.Length; i++)
        {
            Transform found = FindChildRecursive(roots[i].transform, objectName);
            if (found != null)
            {
                return found.gameObject;
            }
        }

        return null;
    }

    static Transform FindChildRecursive(Transform parent, string objectName)
    {
        if (parent.name == objectName)
        {
            return parent;
        }

        for (int i = 0; i < parent.childCount; i++)
        {
            Transform result = FindChildRecursive(parent.GetChild(i), objectName);
            if (result != null)
            {
                return result;
            }
        }

        return null;
    }

    static T FindComponentInScene<T>(Scene scene) where T : Component
    {
        T[] found = FindComponentsInScene<T>(scene);
        return found.Length > 0 ? found[0] : null;
    }

    static T[] FindComponentsInScene<T>(Scene scene) where T : Component
    {
        List<T> results = new List<T>();
        GameObject[] roots = scene.GetRootGameObjects();
        for (int i = 0; i < roots.Length; i++)
        {
            results.AddRange(roots[i].GetComponentsInChildren<T>(true));
        }

        return results.ToArray();
    }

    static void EnsureFolder(string folderPath)
    {
        string[] parts = folderPath.Split('/');
        string current = parts[0];
        for (int i = 1; i < parts.Length; i++)
        {
            string next = current + "/" + parts[i];
            if (!AssetDatabase.IsValidFolder(next))
            {
                AssetDatabase.CreateFolder(current, parts[i]);
            }

            current = next;
        }
    }

    static TMP_FontAsset LoadFont(string path)
    {
        TMP_FontAsset font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
        if (font != null)
        {
            return font;
        }

        return AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
    }

    static Sprite LoadSprite(string path)
    {
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    static Sprite GetBuiltinSprite()
    {
        return AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
    }

    static GameObject CreateUiObject(string name, Transform parent)
    {
        GameObject gameObject = new GameObject(name, typeof(RectTransform));
        gameObject.transform.SetParent(parent, false);
        return gameObject;
    }

    static RectTransform CreatePanel(Transform parent, string name, Color color)
    {
        GameObject panel = CreateUiObject(name, parent);
        Image image = panel.AddComponent<Image>();
        image.sprite = GetBuiltinSprite();
        image.type = Image.Type.Sliced;
        image.color = color;
        return panel.GetComponent<RectTransform>();
    }

    static Image CreateImage(Transform parent, string name, Sprite sprite, Color color)
    {
        GameObject imageObject = CreateUiObject(name, parent);
        Image image = imageObject.AddComponent<Image>();
        image.sprite = sprite != null ? sprite : GetBuiltinSprite();
        image.color = color;
        image.preserveAspect = sprite != null;
        return image;
    }

    static TextMeshProUGUI CreateText(Transform parent, string name, string text, TMP_FontAsset font, float fontSize, Color color, TextAlignmentOptions alignment)
    {
        GameObject textObject = CreateUiObject(name, parent);
        TextMeshProUGUI textComponent = textObject.AddComponent<TextMeshProUGUI>();
        textComponent.font = font;
        textComponent.text = text;
        textComponent.fontSize = fontSize;
        textComponent.color = color;
        textComponent.alignment = alignment;
        textComponent.enableWordWrapping = true;
        textComponent.enableAutoSizing = true;
        textComponent.fontSizeMin = Mathf.Max(14f, fontSize - 8f);
        textComponent.fontSizeMax = fontSize;
        textComponent.overflowMode = TextOverflowModes.Ellipsis;
        return textComponent;
    }

    static void AddOutline(GameObject target, Color color)
    {
        Outline outline = target.AddComponent<Outline>();
        outline.effectColor = color;
        outline.effectDistance = new Vector2(1.5f, -1.5f);
    }

    static void Stretch(RectTransform rect, float left, float right, float top, float bottom)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = new Vector2(left, bottom);
        rect.offsetMax = new Vector2(-right, -top);
    }

    static void SetAnchorRect(RectTransform rect, float minX, float minY, float maxX, float maxY, float left, float bottom, float right, float top)
    {
        rect.anchorMin = new Vector2(minX, minY);
        rect.anchorMax = new Vector2(maxX, maxY);
        rect.offsetMin = new Vector2(left, bottom);
        rect.offsetMax = new Vector2(-right, -top);
    }

    static void SetAnchor(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax, Vector2 size, Vector2 anchoredPosition)
    {
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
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

    static void SetTopBar(RectTransform rect, float height)
    {
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(1f, 1f);
        rect.pivot = new Vector2(0.5f, 1f);
        rect.sizeDelta = new Vector2(0f, height);
        rect.anchoredPosition = Vector2.zero;
    }
}
