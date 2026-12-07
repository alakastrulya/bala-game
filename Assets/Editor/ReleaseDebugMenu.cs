#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

// Tools > Release Test > ...  Quick checks in Play mode without clicking in the Game view.
public static class ReleaseDebugMenu
{
    [MenuItem("Tools/Release Test/Language KK")] static void Kk() { Loc.Set("kk"); Tick(); }
    [MenuItem("Tools/Release Test/Language RU")] static void Ru() { Loc.Set("ru"); Tick(); }
    [MenuItem("Tools/Release Test/Language EN")] static void En() { Loc.Set("en"); Tick(); }

    // the editor placeholder of the UMP form covers the screen; hide it to look at the game
    [MenuItem("Tools/Release Test/Hide Consent Placeholder")]
    static void HideConsent()
    {
        foreach (var go in Object.FindObjectsByType<GameObject>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
            if (go.name.Contains("Consent") && go.transform.parent == null) Object.Destroy(go);
    }

    [MenuItem("Tools/Release Test/Open Wardrobe")] static void Wardrobe() { global::Wardrobe.Open(); Tick(); }

    [MenuItem("Tools/Release Test/Next Costume (preview)")]
    static void NextCostume()
    {
        var w = Object.FindFirstObjectByType<global::Wardrobe>();
        if (w != null) w.SendMessage("Step", 1);
        Tick();
    }

    [MenuItem("Tools/Release Test/Open Settings Prefab (edit mode)")]
    static void OpenSettingsPrefab()
    {
        AssetDatabase.OpenAsset(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/SettingsPanel.prefab"));
        EditorApplication.ExecuteMenuItem("Window/General/Scene");
        if (SceneView.lastActiveSceneView != null) { SceneView.lastActiveSceneView.in2DMode = true; SceneView.lastActiveSceneView.FrameSelected(); }
    }

    [MenuItem("Tools/Release Test/Run GC Benchmark (15 s, in a level)")]
    static void Bench() { GcBenchmark.Run(); Tick(); }

    [MenuItem("Tools/Release Test/Open Language Drop-down")]
    static void Dropdown()
    {
        var e = Object.FindFirstObjectByType<SettingsExtras>();
        if (e != null) e.SendMessage("ToggleDropdown");
        Tick();
    }

    [MenuItem("Tools/Release Test/Open Ads and Data window")]
    static void Advanced() { AdvancedSettings.Open(); Tick(); }

    [MenuItem("Tools/Release Test/Repaint Game View")] static void Repaint() => Tick();

    // when Unity is not the front app the game loop sleeps - run a few frames and redraw
    static void Tick()
    {
        for (int i = 0; i < 3; i++) EditorApplication.QueuePlayerLoopUpdate();
        UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
        EditorApplication.delayCall += () => { EditorApplication.QueuePlayerLoopUpdate(); UnityEditorInternal.InternalEditorUtility.RepaintAllViews(); };
    }

    [MenuItem("Tools/Release Test/Show Settings Panel")]
    static void Settings()
    {
        foreach (var e in Object.FindObjectsByType<SettingsExtras>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            Transform t = e.transform;
            while (t.parent != null && t.parent.GetComponent<Canvas>() == null) t = t.parent;
            t.gameObject.SetActive(true);
            Debug.Log("Shown: " + t.name);
        }
        Tick();
    }

    [MenuItem("Tools/Release Test/Watch Rewarded Ad (unlock shown costume)")]
    static void Rewarded()
    {
        bool shown = AdsManager.ShowRewarded(() => Debug.Log("REWARD CALLBACK - costume would unlock here"));
        Debug.Log(shown ? "Rewarded ad shown" : "Rewarded ad not ready yet");
        Tick();
    }

    [MenuItem("Tools/Release Test/Load Level: Physics Game 3 (boss)")]
    static void Boss() => SceneManager.LoadScene("Physics Game 3");

    [MenuItem("Tools/Release Test/Load Level: Instruction (story)")]
    static void Story() => SceneManager.LoadScene("Instruction");
}
#endif
