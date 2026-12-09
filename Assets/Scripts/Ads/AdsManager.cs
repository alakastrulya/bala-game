using System;
using System.Collections.Generic;
using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
using GoogleMobileAds.Ump.Api;
using UnityEngine;
using UnityEngine.SceneManagement;


public class AdsManager : MonoBehaviour
{
   
#if UNITY_ANDROID
    const string BannerId       = "ca-app-pub-3940256099942544/6300978111";
    const string InterstitialId = "ca-app-pub-3940256099942544/1033173712";
    const string RewardedId     = "ca-app-pub-3940256099942544/5224354917";
#elif UNITY_IPHONE
    const string BannerId       = "ca-app-pub-3940256099942544/2934735716";
    const string InterstitialId = "ca-app-pub-3940256099942544/4411468910";
    const string RewardedId     = "ca-app-pub-3940256099942544/1712485313";
#else
    const string BannerId       = "unused";
    const string InterstitialId = "unused";
    const string RewardedId     = "unused";
#endif

    const float InterstitialGap = 180f;   
    const float RetryDelay = 30f;         
    const string MenuScene = "Main Menu";


    const bool DebugConsentAsEea = true;

    static readonly List<string> TestDeviceIds = new List<string> { };

    public static AdsManager Instance { get; private set; }

    public static bool RewardedReady => Instance != null && Instance.rewarded != null && Instance.rewarded.CanShowAd();
    public static bool PrivacyOptionsRequired =>
        ConsentInformation.PrivacyOptionsRequirementStatus == PrivacyOptionsRequirementStatus.Required;

    public static event Action StateChanged;  

    bool sdkStarted;
    float lastFullScreenAd;
    RewardedAd rewarded;
    InterstitialAd interstitial;
    BannerView banner;
    Action afterInterstitial;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetOnPlay()
    {
        Instance = null;
        StateChanged = null;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Create()
    {
        var go = new GameObject("AdsManager");
        DontDestroyOnLoad(go);
        go.AddComponent<AdsManager>();
    }

    void Awake()
    {
        Instance = this;
        MobileAdsEventExecutor.Initialize();   
        lastFullScreenAd = Time.realtimeSinceStartup;   
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void Start()
    {
        RequestConsent();
    }

    
    void RequestConsent()
    {
#if UNITY_EDITOR
        
        StartSdk();
        return;
#endif
        var request = new ConsentRequestParameters { TagForUnderAgeOfConsent = false };
        if (DebugConsentAsEea && Debug.isDebugBuild)
        {
            request.ConsentDebugSettings = new ConsentDebugSettings
            {
                DebugGeography = DebugGeography.EEA,
                TestDeviceHashedIds = TestDeviceIds
            };
        }

        
        if (ConsentInformation.CanRequestAds()) StartSdk();

        ConsentInformation.Update(request, updateError =>
        {
            MainThread(() =>
            {
                if (updateError != null) Debug.LogWarning("UMP update error: " + updateError.Message);

                ConsentForm.LoadAndShowConsentFormIfRequired(formError =>
                {
                    MainThread(() =>
                    {
                        if (formError != null) Debug.LogWarning("UMP form error: " + formError.Message);
                        if (ConsentInformation.CanRequestAds()) StartSdk();
                        StateChanged?.Invoke();
                    });
                });
            });
        });
    }

    
    public static void ShowPrivacyOptions()
    {
        ConsentForm.ShowPrivacyOptionsForm(error =>
        {
            MainThread(() =>
            {
                if (error != null) Debug.LogWarning("UMP privacy options error: " + error.Message);
                StateChanged?.Invoke();
            });
        });
    }

    
    void StartSdk()
    {
        if (sdkStarted) return;
        sdkStarted = true;

        MobileAds.RaiseAdEventsOnUnityMainThread = true;
        MobileAds.SetiOSAppPauseOnBackground(true);   
        MobileAds.SetRequestConfiguration(new RequestConfiguration
        {
            MaxAdContentRating = MaxAdContentRating.G   
        });

        MobileAds.Initialize(status =>
        {
            MainThread(() =>
            {
                LoadRewarded();
                LoadInterstitial();
                UpdateBanner(SceneManager.GetActiveScene().name);
            });
        });
    }

    
    void LoadRewarded()
    {
        if (rewarded != null) { rewarded.Destroy(); rewarded = null; }

        RewardedAd.Load(RewardedId, new AdRequest(), (ad, error) =>
        {
            if (error != null || ad == null)
            {
                Debug.LogWarning("Rewarded failed to load: " + error);
                Invoke(nameof(LoadRewarded), RetryDelay);
                return;
            }

            rewarded = ad;
            ad.OnAdFullScreenContentClosed += () =>
            {
                lastFullScreenAd = Time.realtimeSinceStartup;
                LoadRewarded();
            };
            ad.OnAdFullScreenContentFailed += e =>
            {
                Debug.LogWarning("Rewarded failed to show: " + e.GetMessage());
                LoadRewarded();
            };
            StateChanged?.Invoke();
        });
    }

    
    public static bool ShowRewarded(Action onReward)
    {
        if (!RewardedReady) return false;

        Instance.rewarded.Show(reward =>
        {
            MainThread(() => onReward?.Invoke());
        });
        return true;
    }

    void LoadInterstitial()
    {
        if (interstitial != null) { interstitial.Destroy(); interstitial = null; }

        InterstitialAd.Load(InterstitialId, new AdRequest(), (ad, error) =>
        {
            if (error != null || ad == null)
            {
                Debug.LogWarning("Interstitial failed to load: " + error);
                Invoke(nameof(LoadInterstitial), RetryDelay);
                return;
            }

            interstitial = ad;
            ad.OnAdFullScreenContentClosed += () =>
            {
                lastFullScreenAd = Time.realtimeSinceStartup;
                LoadInterstitial();
                FinishInterstitial();
            };
            ad.OnAdFullScreenContentFailed += e =>
            {
                Debug.LogWarning("Interstitial failed to show: " + e.GetMessage());
                LoadInterstitial();
                FinishInterstitial();
            };
        });
    }

    
    public static void ShowInterstitialThen(Action then)
    {
        AdsManager m = Instance;
        bool timeOk = m != null && Time.realtimeSinceStartup - m.lastFullScreenAd >= InterstitialGap;

        if (!timeOk || m.interstitial == null || !m.interstitial.CanShowAd())
        {
            then?.Invoke();
            return;
        }

        m.afterInterstitial = then;
        m.interstitial.Show();
    }

    void FinishInterstitial()
    {
        Action then = afterInterstitial;
        afterInterstitial = null;
        then?.Invoke();
    }

    
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        UpdateBanner(scene.name);
    }

    void UpdateBanner(string sceneName)
    {
        bool inMenu = sceneName == MenuScene;

        if (!inMenu)
        {
            if (banner != null) { banner.Destroy(); banner = null; }
            return;
        }

        if (!sdkStarted || banner != null) return;

        banner = new BannerView(BannerId, AdSize.Banner, AdPosition.Bottom);
        banner.OnBannerAdLoadFailed += e => Debug.LogWarning("Banner failed to load: " + e.GetMessage());
        banner.LoadAd(new AdRequest());
    }

    static void MainThread(Action action)
    {
        MobileAdsEventExecutor.ExecuteInUpdate(action);
    }
}
