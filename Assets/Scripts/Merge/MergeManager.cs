using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MergeManager : MonoBehaviour
{
    public static MergeManager Instance { get; private set; }

    [Serializable]
    public class LevelConfig
    {
        public string label = "Item";
        public float radius = 0.35f;
        public Color color = Color.white;
        public int score = 1;
        public Sprite sprite;
    }

    private const string HighScoreKey = "high_score";

    [SerializeField] private LevelConfig[] levels;
    [SerializeField] private GameObject itemPrefab;
    [SerializeField] private int maxDropLevel = 3;
    [SerializeField] private Text scoreText;
    [SerializeField] private Text highScoreText;
    [SerializeField] private float interiorHalfWidth = 2.295f;

    public int Score { get; private set; }
    public int HighScore { get; private set; }
    public bool IsGameOver { get; private set; }
    public int LevelCount => levels.Length;

    public event Action<int> OnScoreChanged;
    public event Action OnGameOver;

    private void Awake()
    {
        Instance = this;

        HighScore = PlayerPrefs.GetInt(HighScoreKey, 0);
        if (highScoreText != null)
            highScoreText.text = "BEST " + HighScore;

        if (levels == null || levels.Length == 0)
        {
            levels = new LevelConfig[]
            {
                new LevelConfig { label = "Lv1", radius = 0.35f, color = new Color(1f, 0.55f, 0.55f), score = 1 },
                new LevelConfig { label = "Lv2", radius = 0.5f,  color = new Color(1f, 0.75f, 0.4f),  score = 3 },
                new LevelConfig { label = "Lv3", radius = 0.65f, color = new Color(1f, 0.95f, 0.4f),  score = 6 },
                new LevelConfig { label = "Lv4", radius = 0.8f,  color = new Color(0.6f, 0.95f, 0.5f), score = 10 },
                new LevelConfig { label = "Lv5", radius = 0.95f, color = new Color(0.5f, 0.85f, 1f),  score = 15 },
                new LevelConfig { label = "Lv6", radius = 1.1f,  color = new Color(0.7f, 0.6f, 1f),   score = 21 },
                new LevelConfig { label = "Lv7", radius = 1.3f,  color = new Color(1f, 0.6f, 0.95f),  score = 28 },
            };
        }
    }

    public LevelConfig GetLevelConfig(int level) => levels[Mathf.Clamp(level, 0, levels.Length - 1)];

    public int GetRandomDropLevel() => UnityEngine.Random.Range(0, Mathf.Clamp(maxDropLevel, 1, levels.Length));

    public MergeItem SpawnItem(int level, Vector3 position)
    {
        GameObject go = Instantiate(itemPrefab, position, Quaternion.identity);
        MergeItem item = go.GetComponent<MergeItem>();
        item.Init(level);
        return item;
    }

    public void MergeItems(MergeItem a, MergeItem b)
    {
        int level = a.Level;
        Vector3 midpoint = (a.transform.position + b.transform.position) / 2f;

        Destroy(a.gameObject);
        Destroy(b.gameObject);

        int nextLevel = level + 1;
        if (nextLevel < levels.Length)
        {
            // A merge near a wall can otherwise spawn the (larger) result already deep inside
            // the wall collider - clamp it back inside the safe interior so physics never has to
            // push a big overlap out through a thin boundary in one step.
            float safeHalfWidth = Mathf.Max(0f, interiorHalfWidth - levels[nextLevel].radius);
            midpoint.x = Mathf.Clamp(midpoint.x, -safeHalfWidth, safeHalfWidth);

            MergeItem newItem = SpawnItem(nextLevel, midpoint);
            newItem.MarkDropped();

            if (SoundManager.Instance != null)
                SoundManager.Instance.PlayMergeSound(level);
        }
        else if (SoundManager.Instance != null)
        {
            // Merging the two highest-level items has nowhere further to go - celebrate
            // that ceiling moment with the fanfare instead of the regular per-level sound.
            SoundManager.Instance.PlayTopMergeFanfare();
        }

        AddScore(levels[Mathf.Min(nextLevel, levels.Length - 1)].score);
    }

    public void AddScore(int amount)
    {
        Score += amount;
        if (scoreText != null)
            scoreText.text = "점수 " + Score.ToString();
        OnScoreChanged?.Invoke(Score);

        if (Score > HighScore)
        {
            HighScore = Score;
            PlayerPrefs.SetInt(HighScoreKey, HighScore);
            PlayerPrefs.Save();
            if (highScoreText != null)
                highScoreText.text = "BEST " + HighScore;
        }
    }

    /// <summary>
    /// 로그인한 계정의 서버 저장 최고점수로 표시값을 덮어쓴다.
    /// 로컬 PlayerPrefs 값은 계정과 무관하게 브라우저에 남아있기 때문에,
    /// 로그인 시점에 항상 이 값으로 동기화해야 다른 계정의 기록이 섞이지 않는다.
    /// </summary>
    public void SetHighScore(int value)
    {
        HighScore = Mathf.Max(0, value);
        PlayerPrefs.SetInt(HighScoreKey, HighScore);
        PlayerPrefs.Save();
        if (highScoreText != null)
            highScoreText.text = "BEST " + HighScore;
    }

    public void TriggerGameOver()
    {
        if (IsGameOver) return;
        IsGameOver = true;
        Debug.Log($"Game Over. Final score: {Score}");
        OnGameOver?.Invoke();
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
