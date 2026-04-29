using UnityEngine;
using UnityEngine.SocialPlatforms;

public class LeaderboardManager : MonoBehaviour
{
    public static LeaderboardManager instance;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        Social.localUser.Authenticate(success =>
        {
            Debug.Log("Game Center Auth: " + success);
        });
    }

    // --- STATIC WRAPPERS (for Button OnClick without dragging the manager) ---

    public static void ShowLeaderboardStatic()
    {
        if (instance != null)
        {
            instance.ShowLeaderboard();
        }
        else
        {
            Debug.LogError("LeaderboardManager instance is null");
        }
    }

    public static void SubmitScoreStatic(long score)
    {
        if (instance != null)
        {
            instance.SubmitScore(score);
        }
        else
        {
            Debug.LogError("LeaderboardManager instance is null");
        }
    }

    // --- EXISTING METHODS ---

    public void ShowLeaderboard()
    {
        Debug.Log("Showing leaderboard");
        Social.ShowLeaderboardUI();
    }

    public void SubmitScore(long score)
    {
        Debug.Log("Submitting score: " + score);

        Social.ReportScore(score, "high_score_leaderboard", success =>
        {
            Debug.Log("Score submitted: " + success);
        });
    }
}