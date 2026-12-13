using System;
using System.Runtime.InteropServices;
using UnityEngine;

public class RankingBridge : MonoBehaviour
{
    public static RankingBridge Instance { get; private set; }

    [Serializable]
    public class RankingEntry
    {
        public int rank;
        public string nickname;
        public int score;
    }

    [Serializable]
    public class MyRankEntry
    {
        public int rank;
        public int score;
    }

    [Serializable]
    private class ScoreSubmitResult
    {
        public bool success;
        public int bestScore;
        public bool isNewBest;
        public string message;
    }

    [Serializable]
    private class RankingResult
    {
        public bool success;
        public RankingEntry[] ranking;
        public MyRankEntry myRank;
        public string message;
    }

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")] private static extern void SubmitScoreToServer(int score);
    [DllImport("__Internal")] private static extern void RequestRanking();
#endif

    public event Action<int, bool> ScoreSubmitted;
    public event Action<RankingEntry[], MyRankEntry> RankingUpdated;
    public event Action<string> RankingError;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        if (MergeManager.Instance != null)
            MergeManager.Instance.OnGameOver += HandleGameOver;
    }

    private void OnDestroy()
    {
        if (MergeManager.Instance != null)
            MergeManager.Instance.OnGameOver -= HandleGameOver;
    }

    private void HandleGameOver()
    {
        SubmitScore(MergeManager.Instance.Score);
    }

    public void SubmitScore(int score)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        SubmitScoreToServer(score);
#else
        Debug.Log($"[RankingBridge] (Editor stub) SubmitScore({score}) - WebGL 빌드에서 로그인 상태로 실행해야 실제로 전송됩니다.");
#endif
    }

    public void RequestRankingList()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        RequestRanking();
#else
        Debug.Log("[RankingBridge] (Editor stub) RequestRanking() - WebGL 빌드에서 로그인 상태로 실행해야 실제로 요청됩니다.");
#endif
    }

    // Called by the web page via unityInstance.SendMessage("RankingBridge", "OnScoreSubmitted", json).
    public void OnScoreSubmitted(string json)
    {
        ScoreSubmitResult result = JsonUtility.FromJson<ScoreSubmitResult>(json);

        if (result.success)
            ScoreSubmitted?.Invoke(result.bestScore, result.isNewBest);
        else
            Debug.LogWarning($"[RankingBridge] 점수 제출 실패: {result.message}");
    }

    // Called by the web page via unityInstance.SendMessage("RankingBridge", "OnRankingReceived", json).
    public void OnRankingReceived(string json)
    {
        RankingResult result = JsonUtility.FromJson<RankingResult>(json);

        if (result.success)
            RankingUpdated?.Invoke(result.ranking, result.myRank);
        else
            RankingError?.Invoke(result.message);
    }
}
