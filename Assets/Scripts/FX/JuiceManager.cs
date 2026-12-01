using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// One object for all game-feel effects: particles, hit flash, screen shake, hit stop, post-processing.
// Created by code before the first scene, lives through scene loads (like AudioManager).
public class JuiceManager : MonoBehaviour
{
    public static JuiceManager Instance { get; private set; }
    public static bool On = true;                  // FX ON/OFF button: the before / after video
    public static Vector3 ShakeOffset { get; private set; }

    FxLibrary lib;
    Volume volume;
    Coroutine freeze;
    bool frozen;
    float shakeLeft, shakeLength, shakeStrength;

    GameObject debugUI;
    TMP_Text fpsLabel, switchLabel;
    float fpsTimer;
    int fpsFrames;

    // ---------- start-up ----------
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatic()
    {
        Instance = null;
        On = true;
        ShakeOffset = Vector3.zero;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Create()
    {
        FxLibrary library = Resources.Load<FxLibrary>("FxLibrary");
        if (library == null)
        {
            Debug.LogWarning("No Assets/Resources/FxLibrary asset, the game has no effects.");
            return;
        }

        GameObject go = new GameObject("JuiceManager");
        DontDestroyOnLoad(go);
        go.AddComponent<JuiceManager>().Init(library);
    }

    void Init(FxLibrary library)
    {
        Instance = this;
        lib = library;
        Application.targetFrameRate = lib.targetFrameRate;

        // one global post-processing Volume for every scene
        volume = gameObject.AddComponent<Volume>();
        volume.isGlobal = true;
        volume.priority = 10f;
        volume.sharedProfile = lib.postProfile;

        if (lib.showDebugUI) CreateDebugUI();
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        CancelHitStop();
        shakeLeft = 0f;
        ShakeOffset = Vector3.zero;

        Camera cam = Camera.main;
        if (cam != null)
        {
            // without this checkbox the Volume does nothing
            cam.GetUniversalAdditionalCameraData().renderPostProcessing = true;
            if (cam.GetComponent<CameraShake>() == null) cam.gameObject.AddComponent<CameraShake>();
        }

        if (debugUI != null) debugUI.SetActive(IsLevelScene(scene.name));
    }

    static bool IsLevelScene(string sceneName)
    {
        LevelCatalog catalog = LevelCatalog.Get;
        if (catalog == null) return false;
        foreach (LevelEntry e in catalog.levels)
            if (e.gameScene == sceneName) return true;
        return false;
    }

    // ---------- game events: one call = every effect for that moment ----------
    public static void EnemyHit(GameObject enemy, Vector3 point)
    {
        if (!Ready) return;
        Spawn(Instance.lib.hitSpark, point);
        HitFlash.Play(enemy, Instance.lib.flashTime);
        HitStop(Instance.lib.hitStopEnemy);
    }

    public static void EnemyDeath(Vector3 point)
    {
        if (!Ready) return;
        Spawn(Instance.lib.enemyDeath, point);
        Shake(Instance.lib.shakeKill);
        HitStop(Instance.lib.hitStopKill);
    }

    public static void BossHit(GameObject boss, Vector3 point)
    {
        if (!Ready) return;
        Spawn(Instance.lib.hitSpark, point);
        HitFlash.Play(boss, Instance.lib.flashTime);
        Shake(Instance.lib.shakeBoss);
        HitStop(Instance.lib.hitStopEnemy);
    }

    public static void PlayerHurt(GameObject player, Vector3 point)
    {
        if (!Ready) return;
        Spawn(Instance.lib.playerHurt, point);
        HitFlash.Play(player, Instance.lib.flashTime);
        Shake(Instance.lib.shakeHurt);
        HitStop(Instance.lib.hitStopHurt);
    }

    public static void Pickup(Vector3 point)
    {
        if (Ready) Spawn(Instance.lib.coinSparkle, point);
    }

    public static void Heal(Vector3 point)
    {
        if (Ready) Spawn(Instance.lib.heal, point);
    }

    public static void Land(Vector3 point, float fallSpeed)
    {
        if (Ready && fallSpeed >= Instance.lib.landSpeed) Spawn(Instance.lib.landDust, point);
    }

    public static void Explosion(Vector3 point)
    {
        if (!Ready) return;
        Spawn(Instance.lib.explosion, point);
        Shake(Instance.lib.shakeExplosion);
    }

    public static void Win()
    {
        if (!Ready) return;
        Camera cam = Camera.main;
        if (cam == null) return;
        float h = cam.orthographicSize;
        float w = h * cam.aspect;
        Vector3 c = cam.transform.position;
        Spawn(Instance.lib.confetti, new Vector3(c.x - w * 0.6f, c.y - h * 0.9f, 0f));
        Spawn(Instance.lib.confetti, new Vector3(c.x + w * 0.6f, c.y - h * 0.9f, 0f));
    }

    static bool Ready => Instance != null && On;

    // ---------- building blocks ----------
    static void Spawn(ParticleSystem prefab, Vector3 point)
    {
        if (prefab == null) return;
        point.z = 0f;
        Instantiate(prefab, point, Quaternion.identity);   // Play On Awake starts it, Stop Action: Destroy removes it
    }

    public static void Shake(float strength)
    {
        if (!Ready) return;
        // a weak shake never cuts a strong one that is still running
        if (Instance.shakeLeft > 0f) strength = Mathf.Max(strength, Instance.shakeStrength);
        Instance.shakeStrength = strength;
        Instance.shakeLength = Instance.lib.shakeTime;
        Instance.shakeLeft = Instance.shakeLength;
    }

    public static void HitStop(float seconds)
    {
        if (!Ready || Instance.frozen || Time.timeScale == 0f) return;   // already frozen or paused
        Instance.freeze = Instance.StartCoroutine(Instance.Freeze(seconds));
    }

    IEnumerator Freeze(float seconds)
    {
        frozen = true;
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(seconds);   // real time: WaitForSeconds would never end
        Time.timeScale = 1f;
        frozen = false;
        freeze = null;
    }

    // Pause and Level Complete call this before they stop time themselves
    public static void CancelHitStop()
    {
        if (Instance == null || !Instance.frozen) return;
        if (Instance.freeze != null) Instance.StopCoroutine(Instance.freeze);
        Instance.freeze = null;
        Instance.frozen = false;
        Time.timeScale = 1f;
    }

    void OnDisable()
    {
        if (frozen) { Time.timeScale = 1f; frozen = false; }   // never leave the game frozen
    }

    void Update()
    {
        // screen shake on scaled time: it stops while the game is paused
        if (shakeLeft > 0f)
        {
            shakeLeft -= Time.deltaTime;
            float k = Mathf.Clamp01(shakeLeft / shakeLength);   // 1 -> 0: the shake decays
            ShakeOffset = (Vector3)(Random.insideUnitCircle * shakeStrength * k * k);
        }
        else ShakeOffset = Vector3.zero;

        UpdateFps();
    }

    // ---------- FPS counter and FX switch ----------
    public static void Toggle()
    {
        On = !On;
        if (Instance == null) return;
        Instance.volume.enabled = On;
        if (Instance.switchLabel != null) Instance.switchLabel.text = On ? "FX: ON" : "FX: OFF";
        if (!On) { CancelHitStop(); Instance.shakeLeft = 0f; }
    }

    void UpdateFps()
    {
        if (fpsLabel == null) return;
        fpsFrames++;
        fpsTimer += Time.unscaledDeltaTime;   // real time: right during hit stop and pause
        if (fpsTimer < 0.5f) return;
        fpsLabel.text = Mathf.RoundToInt(fpsFrames / fpsTimer) + " FPS";
        fpsFrames = 0;
        fpsTimer = 0f;
    }

    void CreateDebugUI()
    {
        debugUI = new GameObject("FxDebugUI");
        debugUI.transform.SetParent(transform, false);
        Canvas canvas = debugUI.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 300;
        CanvasScaler scaler = debugUI.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        debugUI.AddComponent<GraphicRaycaster>();

        // top centre: away from the hearts (left), pause (right) and the controls (bottom)
        fpsLabel = MakeText(debugUI.transform, "60 FPS", new Vector2(-110f, -40f), new Vector2(180f, 60f));

        GameObject btn = new GameObject("FxSwitch");
        btn.transform.SetParent(debugUI.transform, false);
        RectTransform rt = btn.AddComponent<RectTransform>();
        SetRect(rt, new Vector2(100f, -40f), new Vector2(200f, 64f));
        Image img = btn.AddComponent<Image>();
        img.color = new Color(0f, 0f, 0f, 0.45f);
        btn.AddComponent<Button>().onClick.AddListener(Toggle);
        switchLabel = MakeText(btn.transform, "FX: ON", Vector2.zero, new Vector2(200f, 64f));
        switchLabel.rectTransform.anchorMin = switchLabel.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        switchLabel.raycastTarget = false;
    }

    static TMP_Text MakeText(Transform parent, string text, Vector2 pos, Vector2 size)
    {
        GameObject go = new GameObject("Text");
        go.transform.SetParent(parent, false);
        TextMeshProUGUI t = go.AddComponent<TextMeshProUGUI>();
        SetRect(t.rectTransform, pos, size);
        t.text = text;
        t.fontSize = 34f;
        t.alignment = TextAlignmentOptions.Center;
        t.color = Color.white;
        t.outlineWidth = 0.2f;
        t.outlineColor = Color.black;
        return t;
    }

    static void SetRect(RectTransform rt, Vector2 pos, Vector2 size)
    {
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 1f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
    }
}
