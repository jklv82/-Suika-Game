using UnityEngine;

public class PauseController : MonoBehaviour
{
    public static bool IsPaused { get; private set; }

    [SerializeField] private GameObject pauseOverlay;

    public void OnPauseButtonClicked()
    {
        IsPaused = true;
        Time.timeScale = 0f;
        if (pauseOverlay != null)
            pauseOverlay.SetActive(true);
        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayPopupOpen();
    }

    public void OnRestartClicked()
    {
        IsPaused = false;
        Time.timeScale = 1f;
        MergeManager.Instance.Restart();
    }

    public void OnBackClicked()
    {
        IsPaused = false;
        Time.timeScale = 1f;
        if (pauseOverlay != null)
            pauseOverlay.SetActive(false);
        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayPopupClose();
    }
}
