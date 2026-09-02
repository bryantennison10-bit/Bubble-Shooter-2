using UnityEngine;
#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
using Firebase;
using Firebase.Analytics;
#endif

public class FirebaseAnalyticsManager : MonoBehaviour
{
    public static FirebaseAnalyticsManager instance { get; private set; }

    public const string AD_PLACEMENT_INGAME            = "InGame";
    public const string AD_PLACEMENT_INGAME_LEVEL_END  = "InGame_Level_End";
    public const string AD_PLACEMENT_PLAY_POPUP        = "PlayPopUp";
    public const string AD_PLACEMENT_INGAME_LEVEL_START = "InGame_Level_Start";
    public const string AD_PLACEMENT_WIN_SCREEN        = "WinScreen";

    void Awake()
    {
        if (instance != null && instance != this) { Destroy(gameObject); return; }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWith(task =>
        {
            var dependencyStatus = task.Result;
            if (dependencyStatus == DependencyStatus.Available)
            {
                FirebaseAnalytics.SetAnalyticsCollectionEnabled(true);
                Debug.Log("Firebase Analytics initialized.");
            }
            else
            {
                Debug.LogError("Firebase dependencies not available: " + dependencyStatus);
            }
        });
#else
        Debug.Log("Firebase Analytics: Skipped in Editor.");
#endif
    }

    public void LogLevelStart(int levelNumber)
    {
#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
        FirebaseAnalytics.LogEvent("level_start",
            new Parameter("level_number", levelNumber));
        Debug.Log($"Firebase: level_start level={levelNumber}");
#endif
    }

    public void LogLevelUp(int levelNumber, string result, int score, float timeSeconds, int ballsRemaining)
    {
#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
        FirebaseAnalytics.LogEvent("level_up",
            new Parameter("level_number", levelNumber),
            new Parameter("result", result),
            new Parameter("score", score),
            new Parameter("time", (long)timeSeconds),
            new Parameter("balls", ballsRemaining));
        Debug.Log($"Firebase: level_up level={levelNumber} result={result} score={score}");
#endif
    }

    public void LogAdPaid(string placement, string adType = "interstitial")
    {
#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
        FirebaseAnalytics.LogEvent("ad_paid",
            new Parameter("placement", placement),
            new Parameter("ad_type", adType));
        Debug.Log($"Firebase: ad_paid placement={placement} ad_type={adType}");
#endif
    }

    public void LogIapPaid(string productId, double value, string currency = "USD")
    {
#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
        FirebaseAnalytics.LogEvent("iap_paid",
            new Parameter("product_id", productId),
            new Parameter(FirebaseAnalytics.ParameterValue, value),
            new Parameter(FirebaseAnalytics.ParameterCurrency, currency));
        Debug.Log($"Firebase: iap_paid product={productId} value={value} currency={currency}");
#endif
    }
}
