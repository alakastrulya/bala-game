using System;
using System.Collections.Generic;
using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
using GoogleMobileAds.Ump.Api;
using UnityEngine;
using UnityEngine.SceneManagement;

// Created by itself before the first scene, lives in all scenes.
// Order: ask for consent (UMP) -> only if ads may be requested -> start the Mobile Ads SDK -> load ads.
//   Rewarded     - only from the Wardrobe button, the costume is given ONLY inside the reward callback.
//   Interstitial - only between levels (WinMenu.NextLevel), at most once every 3 minutes.
//   Banner       - only in the Main Menu scene, removed as soon as a level starts.
public class AdsManager : MonoBehaviour
{
    // ---------- Google TEST ad units. Real IDs are NOT used while testing. ----------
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

    const float InterstitialGap = 180f;   // seconds between full-screen ads
    const float RetryDelay = 30f;         // if an ad did not load, try again later
    const string MenuScene = "Main Menu";

    // Shows the consent form as if the phone were in Europe, so it can be tested in Kazakhstan.
    // Turn OFF before a real release.
    const bool DebugConsentAsEea = true;
    // Paste the hashed device ID that the UMP SDK prints in the log (Xcode / logcat) here.
    static readonly List<string> TestDeviceIds = new List<string> { };

    public static AdsManager Instance { get; private set; }

    public static bool RewardedReady => Instance != null && Instance.rewarded != null && Instance.rewarded.CanShowAd();
    public static bool PrivacyOptionsRequired =>
        ConsentInformation.PrivacyOptionsRequirementStatus == PrivacyOptionsRequirementStatus.Required;

    public static event Action StateChanged;   // Wardrobe / Settings refresh their buttons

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
        MobileAdsEventExecutor.Initialize();   // the helper that brings SDK callbacks back to the main thread
        lastFullScreenAd = Time.realtimeSinceStartup;   // no interstitial in the first 3 minutes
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

    // ---------- 1. Consent (UMP) ----------
    void RequestConsent()
    {
#if UNITY_EDITOR
        // In the Editor the consent form is only a placeholder that freezes the game until it is clicked.
        // The real form is tested on the phone; here the SDK (with test placeholder ads) starts at once.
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

        // consent from the last session is already known -> ads can start at once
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

    // Settings -> "Consent" button (shown only when the law asks for it)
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

    // ---------- 2. SDK ----------
    void StartSdk()
    {
        if (sdkStarted) return;
        sdkStarted = true;

        MobileAds.RaiseAdEventsOnUnityMainThread = true;
        MobileAds.SetiOSAppPauseOnBackground(true);   // game and music pause while an ad is open on iPhone
        MobileAds.SetRequestConfiguration(new RequestConfiguration
        {
            MaxAdContentRating = MaxAdContentRating.G   // only ads suitable for all ages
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

    // ---------- 3. Rewarded ----------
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

    // The reward is given ONLY here, in the callback, after the player watched the ad.
    // Closing the ad early = no callback = no costume.
    public static bool ShowRewarded(Action onReward)
    {
        if (!RewardedReady) return false;

        Instance.rewarded.Show(reward =>
        {
            MainThread(() => onReward?.Invoke());
        });
        return true;
    }

    // ---------- 4. Interstitial ----------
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

    // WinMenu calls this when the player goes to the NEXT level.
    // If an ad is allowed now, it is shown first; "then" always runs (after the ad or at once).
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

    // ---------- 5. Banner (menus only) ----------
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
