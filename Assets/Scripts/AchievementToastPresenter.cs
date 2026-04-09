using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AchievementToastPresenter : MonoBehaviour
{
    public CanvasGroup canvasGroup;
    public Image iconImage;
    public TMP_Text titleText;
    public TMP_Text descriptionText;

    readonly Queue<KnifeHitAchievementData> _pendingAchievements = new Queue<KnifeHitAchievementData>();
    Coroutine _showRoutine;

    void Awake()
    {
        SetVisible(false, true);
    }

    public void Show(KnifeHitAchievementData achievement)
    {
        if (achievement == null || canvasGroup == null)
        {
            return;
        }

        _pendingAchievements.Enqueue(achievement);
        if (_showRoutine == null)
        {
            _showRoutine = StartCoroutine(ShowQueue());
        }
    }

    IEnumerator ShowQueue()
    {
        while (_pendingAchievements.Count > 0)
        {
            KnifeHitAchievementData achievement = _pendingAchievements.Dequeue();
            Apply(achievement);
            yield return Fade(0f, 1f, 0.18f);
            yield return new WaitForSecondsRealtime(2.1f);
            yield return Fade(1f, 0f, 0.2f);
        }

        _showRoutine = null;
    }

    void Apply(KnifeHitAchievementData achievement)
    {
        if (iconImage != null)
        {
            iconImage.sprite = achievement.icon;
            iconImage.color = Color.white;
        }

        if (titleText != null)
        {
            titleText.text = "Thanh tuu moi";
        }

        if (descriptionText != null)
        {
            descriptionText.text = achievement.title + "  +" + achievement.rewardGold + " G";
        }
    }

    IEnumerator Fade(float from, float to, float duration)
    {
        SetVisible(true, false);
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = duration <= 0f ? 1f : Mathf.Clamp01(elapsed / duration);
            canvasGroup.alpha = Mathf.Lerp(from, to, t);
            yield return null;
        }

        canvasGroup.alpha = to;
        if (to <= 0f)
        {
            SetVisible(false, false);
        }
    }

    void SetVisible(bool visible, bool instant)
    {
        if (canvasGroup == null)
        {
            return;
        }

        canvasGroup.alpha = visible ? 1f : 0f;
        canvasGroup.interactable = visible;
        canvasGroup.blocksRaycasts = visible;

        if (instant && !visible)
        {
            gameObject.SetActive(true);
        }
    }
}
