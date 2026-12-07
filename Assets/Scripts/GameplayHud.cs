using UnityEngine;
using UnityEngine.UI;

public sealed class GameplayHud : MonoBehaviour
{
    [SerializeField] private GameObject controlsHint;
    [SerializeField, Min(1f)] private float hintDuration = 16f;
    [SerializeField] private GameObject resultPanel;
    [SerializeField] private Text resultTitle;
    [SerializeField] private Text retryHint;
    [SerializeField] private Image resultAccent;

    private void Start()
    {
        Invoke(nameof(HideControlsHint), hintDuration);
    }

    public void ShowDeath()
    {
        ShowResult("Bạn đã chết", true, new Color32(247, 111, 96, 255));
    }

    public void ShowCompletion()
    {
        ShowResult("Hoàn thành!", false, new Color32(255, 185, 82, 255));
    }

    private void HideControlsHint()
    {
        controlsHint.SetActive(false);
    }

    private void ShowResult(string title, bool showRetryHint, Color32 accent)
    {
        HideControlsHint();
        resultTitle.text = title;
        resultTitle.rectTransform.anchoredPosition = new Vector2(0f, showRetryHint ? 15f : 0f);
        resultAccent.color = accent;
        retryHint.gameObject.SetActive(showRetryHint);
        resultPanel.SetActive(true);
    }
}
