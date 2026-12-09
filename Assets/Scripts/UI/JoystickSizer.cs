using UnityEngine;
using UnityEngine.SceneManagement;

// Makes the on-screen joystick (StickBG) the same in every level:
// same corner, same margin, and about the same REAL size in centimetres on any device.
// Before: the joystick was 55% of the screen height everywhere, so on a big tablet it was huge.
public static class JoystickSizer
{
    const string StickName = "StickBG";
    const float DesignSize = 300f;                 // StickBG width/height in the prefab
    const float TargetCm = 3.6f;                   // ~ size on a phone, where it felt right
    const float MinUnits = 330f, MaxUnits = 600f;  // canvas units (1080 = screen height)
    static readonly Vector2 Margin = new Vector2(80f, 60f);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Init()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
        FixAll();
    }

    static void OnSceneLoaded(Scene scene, LoadSceneMode mode) => FixAll();

    static void FixAll()
    {
        foreach (RectTransform rt in Object.FindObjectsByType<RectTransform>(FindObjectsInactive.Include))
            if (rt.name == StickName) Fix(rt);
    }

    static void Fix(RectTransform stick)
    {
        Canvas canvas = stick.GetComponentInParent<Canvas>(true);
        if (canvas == null) return;
        Canvas root = canvas.rootCanvas;

        // how big the joystick should be, in canvas units
        float units = MaxUnits;   // old size: keep it if the device does not report its DPI
        if (Screen.dpi > 1f)
        {
            float screenHeightCm = Screen.height / Screen.dpi * 2.54f;
            float canvasHeight = ((RectTransform)root.transform).rect.height;
            if (canvasHeight < 1f) canvasHeight = 1080f;
            units = TargetCm * canvasHeight / screenHeightCm;
        }
        units = Mathf.Clamp(units, MinUnits, MaxUnits);

        // the parent may be scaled itself (SafeArea panel etc.), so compare with the root canvas
        float parentScale = 1f;
        if (stick.parent != null && root.transform.lossyScale.x > 0f)
            parentScale = stick.parent.lossyScale.x / root.transform.lossyScale.x;
        if (parentScale <= 0f) parentScale = 1f;

        float s = units / DesignSize / parentScale;

        stick.anchorMin = Vector2.zero;
        stick.anchorMax = Vector2.zero;
        stick.pivot = Vector2.zero;
        stick.sizeDelta = new Vector2(DesignSize, DesignSize);
        stick.anchoredPosition = Margin / parentScale;
        stick.localScale = new Vector3(s, s, 1f);
    }
}
