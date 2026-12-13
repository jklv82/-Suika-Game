using System.Text;
using UnityEngine;
using UnityEngine.UI;

public class RankingPanel : MonoBehaviour
{
    [SerializeField] private GameObject panelRoot;
    [SerializeField] private GameObject backdrop;
    [SerializeField] private GameObject gameOverOverlay;
    [SerializeField] private Text listText;
    [SerializeField] private Text myRankText;
    [SerializeField] private Text statusText;
    [SerializeField] private Button openButton;
    [SerializeField] private Button closeButton;

    private void Awake()
    {
        if (openButton != null) openButton.onClick.AddListener(Open);
        if (closeButton != null) closeButton.onClick.AddListener(Close);
    }

    private void OnEnable()
    {
        if (RankingBridge.Instance == null) return;
        RankingBridge.Instance.RankingUpdated += HandleRankingUpdated;
        RankingBridge.Instance.RankingError += HandleRankingError;
    }

    private void OnDisable()
    {
        if (RankingBridge.Instance == null) return;
        RankingBridge.Instance.RankingUpdated -= HandleRankingUpdated;
        RankingBridge.Instance.RankingError -= HandleRankingError;
    }

    public void Open()
    {
        // Swap out the game-over screen rather than stacking ranking on top of it -
        // Close() brings it back if we're still in that state.
        if (gameOverOverlay != null && MergeManager.Instance != null && MergeManager.Instance.IsGameOver)
            gameOverOverlay.SetActive(false);

        if (backdrop != null) backdrop.SetActive(true);
        panelRoot.SetActive(true);
        Time.timeScale = 0f;

        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayRankingOpen();

        if (statusText != null) statusText.text = "불러오는 중...";
        if (listText != null) listText.text = "";
        if (myRankText != null) myRankText.text = "";

        RankingBridge.Instance.RequestRankingList();
    }

    public void Close()
    {
        panelRoot.SetActive(false);
        if (backdrop != null) backdrop.SetActive(false);

        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayPopupClose();

        // If the game already ended, re-show the game-over screen instead of leaving the
        // player looking at a frozen board with nothing on top - that screen owns this pause
        // until Restart is pressed, so don't resume time either.
        if (MergeManager.Instance != null && MergeManager.Instance.IsGameOver)
        {
            if (gameOverOverlay != null) gameOverOverlay.SetActive(true);
            return;
        }

        if (PauseController.IsPaused) return;

        Time.timeScale = 1f;
    }

    private void HandleRankingUpdated(RankingBridge.RankingEntry[] ranking, RankingBridge.MyRankEntry myRank)
    {
        if (statusText != null) statusText.text = "";

        if (listText != null)
        {
            if (ranking == null || ranking.Length == 0)
            {
                listText.text = "아직 등록된 기록이 없습니다.";
            }
            else
            {
                StringBuilder sb = new StringBuilder();
                foreach (RankingBridge.RankingEntry entry in ranking)
                    sb.AppendLine($"{entry.rank}. {entry.nickname} - {entry.score}");
                listText.text = sb.ToString();
            }
        }

        if (myRankText != null)
            myRankText.text = myRank != null ? $"내 순위: {myRank.rank}위 ({myRank.score}점)" : "";
    }

    private void HandleRankingError(string message)
    {
        if (statusText != null) statusText.text = message;
    }
}
