using UnityEngine;
using UnityEngine.UI;

public class GameOverController : MonoBehaviour
{
    [SerializeField] private GameObject gameOverOverlay;
    [SerializeField] private Text scoreSummaryText;

    private void Start()
    {
        MergeManager.Instance.OnGameOver += HandleGameOver;
    }

    private void HandleGameOver()
    {
        Time.timeScale = 0f;

        if (scoreSummaryText != null)
        {
            scoreSummaryText.text = $"SCORE {MergeManager.Instance.Score}     BEST {MergeManager.Instance.HighScore}";
        }

        if (gameOverOverlay != null)
            gameOverOverlay.SetActive(true);

        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayGameOver();
    }

    public void OnRestartClicked()
    {
        Time.timeScale = 1f;
        MergeManager.Instance.Restart();
    }

    public void OnBackClicked()
    {
        Time.timeScale = 1f;
        if (gameOverOverlay != null)
            gameOverOverlay.SetActive(false);
    }
}
