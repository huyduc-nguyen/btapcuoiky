using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Process : MonoBehaviour
{
    public AudioClip sound;
    AudioSource _source;

    [Header("Gameplay")]
    public GameObject knife;
    public GameObject apple;
    public GameObject trap;
    public Transform spawnpoint;
    public bool gameover;
    public GameObject[] points;
    public int stage;
    public int target;
    public int throwtrueknife;
    public int toplam;
    public int applecount;
    public Sprite[] bosss;
    public GameObject bossobject;
    public GameObject s;
    public GameObject s2;
    public GameObject s3;
    public bool smashed;
    public int qq = -1;

    [Header("Legacy UI")]
    public Text knifecounttext;
    public Text stagetext;

    [Header("Generated UI")]
    public TMP_Text knifeCountTextModern;
    public TMP_Text stageTextModern;
    public TMP_Text appleCountText;
    public TMP_Text goldCountText;
    public TMP_Text scoreText;
    public TMP_Text gameOverGoldText;
    public TMP_Text gameOverStageText;
    public TMP_Text hudRewardText;
    public TMP_Text gameOverMetaText;
    public Button restartButton;
    public Button mainMenuButton;
    public AchievementToastPresenter achievementToast;
    public GameObject iconpanel;
    public GameObject icon;
    public GameObject gameoverpanel;
    public GameObject ingamepanel;

    public GameObject[] icons;

    int _control;
    int _randomAppleIndex;
    int _randomTrapIndex;
    bool _bossfight;
    bool _gameOverQueued;
    bool _nextStageQueued;
    string _stageLabel;

    void Start()
    {
        KnifeHitProgress.Initialize();

        bool isFreshRun = !PlayerPrefs.HasKey("phase");

        smashed = false;
        gameover = false;
        qq = -1;
        _gameOverQueued = false;
        _nextStageQueued = false;

        _source = GetComponent<AudioSource>();

        if (restartButton != null)
        {
            restartButton.onClick.RemoveAllListeners();
            restartButton.onClick.AddListener(GameOver);
        }

        if (mainMenuButton != null)
        {
            mainMenuButton.onClick.RemoveAllListeners();
            mainMenuButton.onClick.AddListener(GoMainMenu);
        }

        if (achievementToast == null)
        {
            achievementToast = FindFirstObjectByType<AchievementToastPresenter>(FindObjectsInactive.Include);
        }

        if (knifeCountTextModern == null)
        {
            knifeCountTextModern = FindTextByName("KnifeCountText");
        }

        if (stageTextModern == null)
        {
            stageTextModern = FindTextByName("StageText");
        }

        if (appleCountText == null)
        {
            appleCountText = FindTextByName("applecount");
        }

        if (scoreText == null)
        {
            scoreText = FindTextByName("Score");
        }

        KnifeHitProgress.AchievementUnlocked += HandleAchievementUnlocked;

        if (bossobject != null)
        {
            bossobject.SetActive(false);
        }

        if (gameoverpanel != null)
        {
            gameoverpanel.SetActive(false);
        }

        if (ingamepanel != null)
        {
            ingamepanel.SetActive(true);
        }

        stage = PlayerPrefs.GetInt("phase", 1);
        toplam = PlayerPrefs.GetInt("toplam", 0);
        applecount = KnifeHitProgress.GetTotalApplesCollected();

        if (isFreshRun)
        {
            KnifeHitProgress.RecordRunStarted();
        }

        KnifeHitProgress.RecordStageVisited(stage);

        Control();
        UpdateStageLabel("Stage " + stage);
        ObjectSpawn();
        Createicon();

        if (_control % 5 == 0)
        {
            BossStage();
            _bossfight = true;
        }
        else
        {
            _bossfight = false;
        }

        RefreshHud();
    }

    void OnDestroy()
    {
        KnifeHitProgress.AchievementUnlocked -= HandleAchievementUnlocked;
    }

    IEnumerator GoverPanel()
    {
        yield return new WaitForSecondsRealtime(0.33f);

        if (gameoverpanel != null)
        {
            gameoverpanel.SetActive(true);
        }

        if (ingamepanel != null)
        {
            ingamepanel.SetActive(false);
        }

        UpdateGameOverSummary();
    }

    public void GoMainMenu()
    {
        ResetRunState();
        SceneManager.LoadScene("MainMenu");
    }

    void Update()
    {
        RefreshHud();

        if (gameover)
        {
            if (!_gameOverQueued)
            {
                _gameOverQueued = true;
                StartCoroutine(GoverPanel());
            }
        }
        else if (!_nextStageQueued && throwtrueknife == target)
        {
            _nextStageQueued = true;
            StartCoroutine(NextStage());
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            GoMainMenu();
        }
    }

    void BossStage()
    {
        if (bossobject == null)
        {
            return;
        }

        bossobject.SetActive(true);

        if (s != null)
        {
            s.SetActive(false);
        }

        if (s2 != null)
        {
            s2.SetActive(false);
        }

        if (s3 != null)
        {
            s3.SetActive(false);
        }

        if (bosss == null || bosss.Length == 0)
        {
            UpdateStageLabel("Boss Stage");
            return;
        }

        int bos = Random.Range(0, bosss.Length);
        SpriteRenderer spriteRenderer = bossobject.GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            spriteRenderer.sprite = bosss[bos];
        }

        switch (bos)
        {
            case 0:
                UpdateStageLabel("Boss: Cheese");
                break;
            case 1:
                UpdateStageLabel("Boss: Tomato");
                break;
            case 2:
                UpdateStageLabel("Boss: Lemon");
                break;
            case 3:
                UpdateStageLabel("Boss: Sushi");
                break;
            case 4:
                UpdateStageLabel("Boss: Donut");
                break;
            default:
                UpdateStageLabel("Boss Stage");
                break;
        }
    }

    public void GameOver()
    {
        ResetRunState();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void OnAppleCollected(int goldReward)
    {
        applecount = KnifeHitProgress.GetTotalApplesCollected();

        if (hudRewardText != null && !gameover)
        {
            hudRewardText.text = "+" + goldReward + " G";
        }

        RefreshHud();
    }

    void Createicon()
    {
        if (iconpanel == null || icon == null)
        {
            return;
        }

        VerticalLayoutGroup layout = iconpanel.GetComponent<VerticalLayoutGroup>();
        if (layout != null)
        {
            layout.childControlHeight = true;
            layout.childControlWidth = target > 2;
        }

        icons = new GameObject[target];
        for (int i = 0; i < target; i++)
        {
            GameObject createdIcon = Instantiate(icon, iconpanel.transform);
            createdIcon.transform.SetParent(iconpanel.transform, false);
            icons[i] = createdIcon;
        }
    }

    void Control()
    {
        _control = PlayerPrefs.GetInt("phase", 1);
        if (_control <= 2)
        {
            target = Random.Range(2, 5);
        }
        else
        {
            target = Random.Range(4, 8);
        }
    }

    public void Smash()
    {
        GameObject[] head = GameObject.FindGameObjectsWithTag("front");
        foreach (GameObject item in head)
        {
            BoxCollider2D collider = item.GetComponent<BoxCollider2D>();
            if (collider != null)
            {
                collider.enabled = false;
            }
        }

        if (_bossfight)
        {
            return;
        }

        smashed = true;
        if (icons != null && icons.Length > 0 && target - 1 >= 0 && target - 1 < icons.Length && icons[target - 1] != null)
        {
            Image iconImage = icons[target - 1].GetComponent<Image>();
            if (iconImage != null)
            {
                iconImage.color = Color.black;
            }
        }

        if (_source != null && sound != null)
        {
            _source.PlayOneShot(sound);
        }

        LaunchSlice(s);
        LaunchSlice(s2);
        LaunchSlice(s3);
    }

    IEnumerator NextStage()
    {
        int reward = KnifeHitProgress.RecordStageCleared(stage, _bossfight);
        if (hudRewardText != null)
        {
            hudRewardText.text = "+" + reward + " G";
        }

        float waitTime = _bossfight ? 0.15f : 0.75f;
        yield return new WaitForSecondsRealtime(waitTime);

        stage++;
        PlayerPrefs.SetInt("phase", stage);
        PlayerPrefs.Save();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void Spawn()
    {
        if (gameover)
        {
            return;
        }

        if (knife != null && spawnpoint != null)
        {
            Instantiate(knife, spawnpoint.transform.position, Quaternion.identity);
        }

        qq++;
        if (icons != null && qq >= 0 && qq < icons.Length && icons[qq] != null)
        {
            Image iconImage = icons[qq].GetComponent<Image>();
            if (iconImage != null)
            {
                iconImage.color = Color.black;
            }
        }

        toplam++;
        PlayerPrefs.SetInt("toplam", toplam);
        PlayerPrefs.Save();
        RefreshHud();
    }

    void CreateApple()
    {
        _randomAppleIndex = GetRandomAvailablePointIndex();
        if (_randomAppleIndex < 0 || apple == null)
        {
            return;
        }

        GameObject createdApple = Instantiate(apple, points[_randomAppleIndex].transform);
        createdApple.transform.SetParent(points[_randomAppleIndex].transform, false);
    }

    void CreateTrap()
    {
        _randomTrapIndex = GetRandomAvailablePointIndex();
        if (_randomTrapIndex < 0 || trap == null)
        {
            return;
        }

        GameObject createdTrap = Instantiate(trap, points[_randomTrapIndex].transform.position, Quaternion.identity);
        createdTrap.transform.SetParent(points[_randomTrapIndex].transform, false);
        points[_randomTrapIndex].transform.localRotation = Quaternion.Euler(0f, 0f, GetTrapRotation(_randomTrapIndex));
    }

    void ObjectSpawn()
    {
        if (stage == 1)
        {
            CreateApple();
            return;
        }

        int objectCount = Random.Range(1, 4);
        for (int i = 0; i < objectCount; i++)
        {
            float chance = Random.Range(0f, 10f);
            if (chance <= 5f)
            {
                CreateApple();
            }
            else
            {
                CreateTrap();
            }
        }
    }

    void HandleAchievementUnlocked(KnifeHitAchievementData achievement)
    {
        if (achievementToast != null)
        {
            achievementToast.Show(achievement);
        }
    }

    void UpdateGameOverSummary()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score " + toplam;
        }

        if (gameOverGoldText != null)
        {
            gameOverGoldText.text = "Gold " + KnifeHitProgress.GetGold();
        }

        if (gameOverStageText != null)
        {
            gameOverStageText.text = "Best " + KnifeHitProgress.GetHighestStageReached();
        }

        if (gameOverMetaText != null)
        {
            gameOverMetaText.text = "Runs " + KnifeHitProgress.GetRunsStarted();
        }
    }

    void RefreshHud()
    {
        applecount = KnifeHitProgress.GetTotalApplesCollected();

        SetLabelText(knifecounttext, knifeCountTextModern, toplam.ToString());
        SetLabelText(stagetext, stageTextModern, _stageLabel);

        if (appleCountText != null)
        {
            appleCountText.text = applecount.ToString();
        }

        if (goldCountText != null)
        {
            goldCountText.text = KnifeHitProgress.GetGold().ToString();
        }
    }

    void UpdateStageLabel(string value)
    {
        _stageLabel = value;
        SetLabelText(stagetext, stageTextModern, _stageLabel);
    }

    void SetLabelText(Text legacyText, TMP_Text modernText, string value)
    {
        if (legacyText != null)
        {
            legacyText.text = value;
        }

        if (modernText != null)
        {
            modernText.text = value;
        }
    }

    void ResetRunState()
    {
        PlayerPrefs.DeleteKey("phase");
        PlayerPrefs.DeleteKey("toplam");
        PlayerPrefs.Save();
    }

    void LaunchSlice(GameObject slice)
    {
        if (slice == null)
        {
            return;
        }

        Rigidbody2D body = slice.GetComponent<Rigidbody2D>();
        if (body == null)
        {
            return;
        }

        body.linearVelocity = new Vector2(Random.Range(-20f, 20f), Random.Range(-20f, 20f));
    }

    int GetRandomAvailablePointIndex()
    {
        if (points == null || points.Length == 0)
        {
            return -1;
        }

        int startIndex = Random.Range(0, points.Length);
        for (int i = 0; i < points.Length; i++)
        {
            int index = (startIndex + i) % points.Length;
            if (points[index] != null && points[index].transform.childCount == 0)
            {
                return index;
            }
        }

        return -1;
    }

    float GetTrapRotation(int index)
    {
        switch (index)
        {
            case 0:
                return 180f;
            case 1:
                return 0f;
            case 2:
                return -90f;
            case 3:
                return 90f;
            case 4:
                return -140f;
            case 5:
                return 45f;
            case 6:
                return -45f;
            case 7:
                return 140f;
            default:
                return 0f;
        }
    }

    TMP_Text FindTextByName(string objectName)
    {
        GameObject target = GameObject.Find(objectName);
        if (target == null)
        {
            return null;
        }

        return target.GetComponent<TMP_Text>();
    }
}
