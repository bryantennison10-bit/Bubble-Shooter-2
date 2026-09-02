using UnityEngine;
#if UNITY_ANDROID || UNITY_IOS
using GoogleMobileAds.Api;
#endif

public class GoogleAdsManager : MonoBehaviour
{
    public static GoogleAdsManager instance { get; private set; }

    [Tooltip("Ads sirf is level ke baad dikhenge (default: 5 levels clear hone ke baad)")]
    [SerializeField] private int minLevelForAds = 6;

    // PlayerPrefs 'Level' = next unlocked level, so level 5 clear = Level 6
    private bool IsAdAllowed() => PlayerPrefs.GetInt("Level", 1) >= minLevelForAds;

    void Awake()
    {
        if (instance != null && instance != this) { Destroy(gameObject); return; }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
#if UNITY_ANDROID || UNITY_IOS
        MobileAds.RaiseAdEventsOnUnityMainThread = true;
        MobileAds.Initialize((InitializationStatus initStatus) =>
        {
            if (initStatus == null)
            {
                Debug.LogError("Google Mobile Ads initialization failed.");
                return;
            }
            Debug.Log("Google Mobile Ads SDK initialized.");
            if (IsAdAllowed()) LoadBannerAd();
            LoadInterstitialAd();
            LoadRewardedAd();
        });
#else
        Debug.Log("AdMob: Skipped in Editor.");
#endif
    }

    #region Banner Ad

#if UNITY_ANDROID || UNITY_IOS

#if UNITY_ANDROID
    private string _adUnitId = "ca-app-pub-7176866853728675/4601669805";
#elif UNITY_IPHONE
    private string _adUnitId = "ca-app-pub-3940256099942544/2934735716";
#endif

    BannerView _bannerView;

    public void CreateBannerView()
    {
        if (_bannerView != null) DestroyAd();
        _bannerView = new BannerView(_adUnitId, AdSize.Banner, AdPosition.Bottom);
    }

    public void LoadBannerAd()
    {
        if (!IsAdAllowed()) { Debug.Log("Banner locked: level 5 complete nahi hua."); return; }
        if (_bannerView == null) CreateBannerView();
        var adRequest = new AdRequest();
        _bannerView.LoadAd(adRequest);
    }

    public void ShowBanner(string placement = FirebaseAnalyticsManager.AD_PLACEMENT_INGAME)
    {
        if (!IsAdAllowed()) { Debug.Log("Ads locked: level 5 complete nahi hua."); return; }
        if (_bannerView == null) LoadBannerAd();
        else _bannerView.Show();
        FirebaseAnalyticsManager.instance?.LogAdPaid(placement, "banner");
    }

    public void HideBanner()
    {
        _bannerView?.Hide();
    }

    void DestroyAd()
    {
        if (_bannerView != null) { _bannerView.Destroy(); _bannerView = null; }
    }

#else
    public void LoadBannerAd() { }
    public void ShowBanner(string placement = "") { }
    public void HideBanner() { }
#endif
    #endregion

    #region Interstitial Ad

#if UNITY_ANDROID || UNITY_IOS

#if UNITY_ANDROID
    private string _adInterstitial = "ca-app-pub-7176866853728675/1975506463";
#elif UNITY_IPHONE
    private string _adInterstitial = "ca-app-pub-3940256099942544/4411468910";
#endif

    InterstitialAd _interstitialAd;

    public void LoadInterstitialAd()
    {
        if (_interstitialAd != null) { _interstitialAd.Destroy(); _interstitialAd = null; }
        var adRequest = new AdRequest();
        InterstitialAd.Load(_adInterstitial, adRequest, (InterstitialAd ad, LoadAdError error) =>
        {
            if (error != null || ad == null) { Debug.LogError("Interstitial ad failed: " + error); return; }
            Debug.Log("Interstitial ad loaded.");
            _interstitialAd = ad;
        });
    }

    public void ShowInterstitialAd(string placement = FirebaseAnalyticsManager.AD_PLACEMENT_INGAME_LEVEL_END)
    {
        if (!IsAdAllowed()) { Debug.Log("Ads locked: level 5 complete nahi hua."); return; }
        if (_interstitialAd != null && _interstitialAd.CanShowAd())
        {
            _interstitialAd.Show();
            FirebaseAnalyticsManager.instance?.LogAdPaid(placement, "interstitial");
            RegisterReloadHandler(_interstitialAd);
        }
        else
        {
            LoadInterstitialAd();
        }
    }

    private void RegisterReloadHandler(InterstitialAd interstitialAd)
    {
        interstitialAd.OnAdFullScreenContentClosed += () => LoadInterstitialAd();
        interstitialAd.OnAdFullScreenContentFailed += (AdError error) => LoadInterstitialAd();
    }

#else
    public void LoadInterstitialAd() { }
    public void ShowInterstitialAd(string placement = "") { }
#endif
    #endregion

    #region Rewarded Ad

#if UNITY_ANDROID || UNITY_IOS

#if UNITY_ANDROID
    private string _adUnitIdrewarded = "ca-app-pub-7176866853728675/3279146559";
#elif UNITY_IPHONE
    private string _adUnitIdrewarded = "ca-app-pub-3940256099942544/1712485313";
#endif

    private RewardedAd _rewardedAd;

    public void LoadRewardedAd()
    {
        if (_rewardedAd != null) { _rewardedAd.Destroy(); _rewardedAd = null; }
        var adRequest = new AdRequest();
        RewardedAd.Load(_adUnitIdrewarded, adRequest, (RewardedAd ad, LoadAdError error) =>
        {
            if (error != null || ad == null) { Debug.LogError("Rewarded ad failed: " + error); return; }
            Debug.Log("Rewarded ad loaded.");
            _rewardedAd = ad;
            RegisterReloadHandler(_rewardedAd);
        });
    }

    public bool IsRewardedAdLoaded()
    {
        return _rewardedAd != null && _rewardedAd.CanShowAd();
    }

    public void ShowRewardedAd(System.Action onRewarded = null, string placement = FirebaseAnalyticsManager.AD_PLACEMENT_INGAME)
    {
        // Rewarded ads always allowed from level 1
        if (_rewardedAd != null && _rewardedAd.CanShowAd())
        {
            _rewardedAd.Show((Reward reward) =>
            {
                Debug.Log($"Rewarded: {reward.Type}, {reward.Amount}");
                FirebaseAnalyticsManager.instance?.LogAdPaid(placement, "rewarded");
                onRewarded?.Invoke();
            });
        }
        else
        {
            // Ad load nahi hua - sirf reload karo, reward mat do
            LoadRewardedAd();
        }
    }

    private void RegisterReloadHandler(RewardedAd ad)
    {
        ad.OnAdFullScreenContentClosed += () => LoadRewardedAd();
        ad.OnAdFullScreenContentFailed += (AdError error) => LoadRewardedAd();
    }

#else
    public void LoadRewardedAd() { }
    public bool IsRewardedAdLoaded() { return true; } // Editor always returns true for testing
    public void ShowRewardedAd(System.Action onRewarded = null, string placement = "") { onRewarded?.Invoke(); }
#endif
    #endregion
}
