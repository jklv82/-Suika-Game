using System;
using UnityEngine;

public class WebAuthBridge : MonoBehaviour
{
    public static WebUserData CurrentUser { get; private set; }

    public void OnWebLogin(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            Debug.LogError("로그인 데이터 JSON이 비어 있습니다.");
            return;
        }

        try
        {
            CurrentUser = JsonUtility.FromJson<WebUserData>(json);

            Debug.Log(
                $"웹 로그인 완료: {CurrentUser.nickname}"
            );

            // 계정별 최고점수 표시(PlayerPrefs)가 다른 ID로 접속해도 남아있는 문제를 막기 위해
            // 로그인 시 서버가 알려준 진짜 계정 점수로 곧바로 덮어쓴다.
            if (MergeManager.Instance != null)
                MergeManager.Instance.SetHighScore(CurrentUser.bestScore);
        }
        catch (Exception exception)
        {
            Debug.LogError(
                $"웹 로그인 JSON 변환 실패: {exception.Message}"
            );
        }
    }

    public void OnWebLogout(string _)
    {
        CurrentUser = null;

        Debug.Log("웹 로그아웃 완료");
    }
}

[Serializable]
public class WebUserData
{
    public int userId;
    public string loginId;
    public string nickname;
    public int bestScore;
}
