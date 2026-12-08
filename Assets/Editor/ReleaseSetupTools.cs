using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine;

// Tools > Release > ...
//   Fill Localization Library  - finds every X_ru / X_kk picture in Assets/UI/Lang and pairs it with the English X
//   Fill Costume Library       - pairs every recoloured sheet in Assets/Costumes with the usual one
//   Apply Android Release Settings - IL2CPP, ARM64, API levels, App Bundle, version
public static class ReleaseSetupTools
{
    const string LangFolder = "Assets/UI/Lang";
    const string CostumeFolder = "Assets/Costumes";
    const string ResourcesFolder = "Assets/Resources";
    const string FontGuid = "00404128805474e0daad2be50b8aad8c";   // PressStart2P-Regular 2 SDF (has all Kazakh letters)
    static readonly string[] CostumeOrder = { "Red", "Green", "Star" };
    const string PreviewSheet = "IMG_1612 (1)";

    [MenuItem("Tools/Release/1. Fill Localization Library")]
    public static void FillLocalization()
    {
        LocLibrary lib = LoadOrCreate<LocLibrary>(ResourcesFolder + "/LocLibrary.asset");

        var sets = new List<LocLibrary.SpriteSet>();
        foreach (string ruPath in Directory.GetFiles(LangFolder + "/ru", "*_ru.png"))
        {
            string baseName = Path.GetFileNameWithoutExtension(ruPath);
            baseName = baseName.Substring(0, baseName.Length - 3);
            Sprite en = FindSprite(baseName);
            if (en == null)
            {
                Debug.LogWarning("No English sprite called " + baseName + " - skipped (is it in the project?)");
                continue;
            }
            sets.Add(new LocLibrary.SpriteSet
            {
                en = en,
                ru = LoadSprite(ruPath.Replace('\\', '/')),
                kk = LoadSprite((LangFolder + "/kk/" + baseName + "_kk.png"))
            });
        }
        lib.sprites = sets.ToArray();

        lib.font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(AssetDatabase.GUIDToAssetPath(FontGuid));
        lib.langKk = FindSprite("Btn_Lang_KK");
        lib.langRu = FindSprite("Btn_Lang_RU");
        lib.langEn = FindSprite("Btn_Lang_EN");
        lib.langPickKk = FindSprite("Btn_LangPick_KK");
        lib.langPickRu = FindSprite("Btn_LangPick_RU");
        lib.langPickEn = FindSprite("Btn_LangPick_EN");
        lib.arrowLeft = FindSprite("Btn_Arrow_L");
        lib.arrowRight = FindSprite("Btn_Arrow_R");
        lib.panelFrame = FindSprite("Panel_Frame");
        lib.lockIcon = FindSprite("Lock");

        EditorUtility.SetDirty(lib);
        AssetDatabase.SaveAssets();
        Debug.Log($"Localization Library: {sets.Count} pictures in 3 languages, font = {(lib.font ? lib.font.name : "NOT FOUND")}");
        Selection.activeObject = lib;
    }

    [MenuItem("Tools/Release/2. Fill Costume Library")]
    public static void FillCostumes()
    {
        CostumeLibrary lib = LoadOrCreate<CostumeLibrary>(ResourcesFolder + "/CostumeLibrary.asset");
        var list = new List<CostumeLibrary.Costume>();

        // which sheets were recoloured = the file names inside the first costume folder
        string[] sheetNames = Directory.GetFiles(CostumeFolder + "/" + CostumeOrder[0], "*.png")
            .Select(Path.GetFileName).ToArray();

        var originals = new List<Sprite>();
        foreach (string file in sheetNames)
        {
            string path = AssetDatabase.FindAssets(Path.GetFileNameWithoutExtension(file) + " t:Texture2D")
                .Select(AssetDatabase.GUIDToAssetPath)
                .FirstOrDefault(p => Path.GetFileName(p) == file && !p.StartsWith(CostumeFolder));
            if (path == null) { Debug.LogWarning("Original sheet not found: " + file); continue; }
            originals.AddRange(AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>());
        }
        list.Add(MakeCostume("costume_0", originals));

        for (int i = 0; i < CostumeOrder.Length; i++)
        {
            var sprites = new List<Sprite>();
            foreach (string file in sheetNames)
                sprites.AddRange(AssetDatabase.LoadAllAssetsAtPath(CostumeFolder + "/" + CostumeOrder[i] + "/" + file).OfType<Sprite>());
            list.Add(MakeCostume("costume_" + (i + 1), sprites));
        }

        // the rarer the costume, the more rewarded ads it takes: red 1, green 3, star 5
        int[] ads = { 1, 1, 3, 5 };
        for (int i = 0; i < list.Count && i < ads.Length; i++) list[i].adsToUnlock = ads[i];
        lib.costumes = list.ToArray();
        EditorUtility.SetDirty(lib);
        AssetDatabase.SaveAssets();
        Debug.Log("Costume Library: " + string.Join(", ", list.Select(c => c.nameKey + " (" + c.sprites.Length + " sprites)")));
        Selection.activeObject = lib;
    }

    static CostumeLibrary.Costume MakeCostume(string key, List<Sprite> sprites)
    {
        // the preview is the biggest frame of the idle sheet
        Sprite preview = sprites.Where(s => s.texture.name == PreviewSheet)
            .OrderByDescending(s => s.rect.width * s.rect.height).FirstOrDefault();
        return new CostumeLibrary.Costume { nameKey = key, preview = preview, sprites = sprites.ToArray() };
    }

    [MenuItem("Tools/Release/3. Apply Android Release Settings")]
    public static void ApplyAndroidSettings()
    {
        var android = NamedBuildTarget.Android;
        PlayerSettings.productName = "Bala";
        PlayerSettings.SetApplicationIdentifier(android, "com.alakastrulya.bala");
        PlayerSettings.bundleVersion = "1.0.0";
        PlayerSettings.Android.bundleVersionCode = Mathf.Max(1, PlayerSettings.Android.bundleVersionCode);
        PlayerSettings.SetScriptingBackend(android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;   // lowest that Unity 6.6 allows
        PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevel36;
        EditorUserBuildSettings.buildAppBundle = true;
        AssetDatabase.SaveAssets();
        Debug.Log("Android: Bala 1.0.0 (code " + PlayerSettings.Android.bundleVersionCode + "), IL2CPP, ARM64, min API 26, target API 36, App Bundle ON. " +
                  "Now set the keystore in Player Settings > Publishing Settings.");
    }

    [MenuItem("Tools/Release/4. Version Code +1")]
    public static void BumpVersionCode()
    {
        PlayerSettings.Android.bundleVersionCode++;
        AssetDatabase.SaveAssets();
        Debug.Log("Android version code is now " + PlayerSettings.Android.bundleVersionCode);
    }

    [MenuItem("Tools/Release/5. Add Costumes Button + Settings Extras")]
    public static void AddMenuParts()
    {
        // ---- Main Menu: Start, Levels, Costumes, Settings, Quit in one column ----
        Scene scene = EditorSceneManager.OpenScene("Assets/Scenes/Main Menu.unity", OpenSceneMode.Single);
        GameObject panel = scene.GetRootGameObjects().Select(r => r.transform.Find("MainPanel")).FirstOrDefault(t => t != null)?.gameObject;
        if (panel == null) { Debug.LogError("MainPanel not found in Main Menu"); return; }

        Transform settings = panel.transform.Find("Btn_Settings");
        Transform wardrobe = panel.transform.Find("Btn_Wardrobe");
        if (wardrobe == null)
        {
            GameObject copy = Object.Instantiate(settings.gameObject, panel.transform);
            copy.name = "Btn_Wardrobe";
            copy.GetComponent<Image>().sprite = FindSprite("Btn_Wardrobe");
            copy.GetComponent<Button>().onClick = new Button.ButtonClickedEvent();   // no old Settings action
            copy.AddComponent<WardrobeButton>();
            wardrobe = copy.transform;
            Undo.RegisterCreatedObjectUndo(copy, "Add Costumes button");
        }

        string[] order = { "Btn_Start", "Btn_Levels", "Btn_Wardrobe", "Btn_Settings", "Btn_Quit" };
        Transform levels = panel.transform.Find("Btn_Levels");
        wardrobe.SetSiblingIndex(levels.GetSiblingIndex() + 1);
        for (int i = 0; i < order.Length; i++)
        {
            var rt = (RectTransform)panel.transform.Find(order[i]);
            if (rt == null) continue;
            rt.anchoredPosition = new Vector2(0f, 256f - 128f * i);
            rt.sizeDelta = new Vector2(356f, 114f);
        }
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        // ---- Settings panel prefab (menu and pause): language + privacy rows ----
        const string prefabPath = "Assets/Prefabs/SettingsPanel.prefab";
        GameObject root = PrefabUtility.LoadPrefabContents(prefabPath);
        if (root.transform.Find("Extras") == null)
        {
            var go = new GameObject("Extras", typeof(RectTransform));
            var rt = (RectTransform)go.transform;
            rt.SetParent(root.transform, false);
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(0f, -225f);
            rt.sizeDelta = new Vector2(900f, 150f);
            var extras = go.AddComponent<SettingsExtras>();
            var so = new SerializedObject(extras);
            so.FindProperty("rowHeight").floatValue = 64f;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
        PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
        PrefabUtility.UnloadPrefabContents(root);

        Debug.Log("Main Menu: Costumes button added. SettingsPanel: language + privacy rows added.");
    }

    [MenuItem("Tools/Release/6. Fix Settings Panel Layout")]
    public static void FixSettingsLayout()
    {
        const string prefabPath = "Assets/Prefabs/SettingsPanel.prefab";
        UnityEditor.SceneManagement.StageUtility.GoToMainStage();
        GameObject root = PrefabUtility.LoadPrefabContents(prefabPath);
        Transform frame = root.transform.Find("Frame");
        Transform sounds = frame.Find("LabelSounds");
        var music = (RectTransform)root.transform.Find("Slider");
        var soundsSlider = (RectTransform)root.transform.Find("SliderSounds");
        var toggle = (RectTransform)root.transform.Find("Toggle");
        var effects = (RectTransform)frame.Find("Effects");

        // "MUSIC" was 5 separate letter pictures - one picture can be translated, 5 letters can't
        var labelMusic = (RectTransform)frame.Find("LabelMusic");
        if (labelMusic == null)
        {
            foreach (Transform letter in frame.Cast<Transform>().Where(t => t.name == "M" || t.name.StartsWith("M (")).ToList())
                Object.DestroyImmediate(letter.gameObject);
            labelMusic = (RectTransform)Object.Instantiate(sounds.gameObject, frame).transform;
            labelMusic.name = "LabelMusic";
            labelMusic.GetComponent<Image>().sprite = FindSprite("Label_MusicFull");
            labelMusic.anchoredPosition = ((RectTransform)sounds).anchoredPosition + new Vector2(0f, music.anchoredPosition.y - soundsSlider.anchoredPosition.y);
        }

        // rows: Music, Sounds, Effects, Language, Privacy - above the Close / Reset buttons
        Move(music, labelMusic, 125f);
        Move(soundsSlider, (RectTransform)sounds, 45f);
        Move(toggle, effects, -35f);

        var extras = (RectTransform)root.transform.Find("Extras");
        if (extras != null)
        {
            extras.anchoredPosition = Vector2.zero;
            extras.sizeDelta = new Vector2(1400f, 400f);
            var so = new SerializedObject(extras.GetComponent<SettingsExtras>());
            so.FindProperty("rowHeight").floatValue = 80f;
            so.FindProperty("languageRow").vector2Value = new Vector2(-330f, -35f);   // left of "Effects"
            so.FindProperty("privacyRow").vector2Value = new Vector2(0f, -120f);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
        PrefabUtility.UnloadPrefabContents(root);
        Debug.Log("SettingsPanel: one Music label, rows moved, language + privacy rows above the buttons.");
    }

    // moves a row (control + its label) so the control is at y, the label keeps its offset
    static void Move(RectTransform control, RectTransform label, float y)
    {
        float dy = y - control.anchoredPosition.y;
        control.anchoredPosition += new Vector2(0f, dy);
        if (label != null) label.anchoredPosition += new Vector2(0f, dy);
    }

    // Two columns inside the wooden frame, the same on every screen shape (phone, wide phone, iPad):
    //   labels end at x = -150, controls start at x = -120; rows go down from the title.
    const float LabelRight = -150f, ControlsLeft = -120f, LabelHeight = 60f;

    [MenuItem("Tools/Release/9. Settings Panel: Clean Grid Layout")]
    public static void SettingsGridLayout()
    {
        const string prefabPath = "Assets/Prefabs/SettingsPanel.prefab";
        UnityEditor.SceneManagement.StageUtility.GoToMainStage();
        GameObject root = PrefabUtility.LoadPrefabContents(prefabPath);
        var frame = (RectTransform)root.transform.Find("Frame");

        // The frame was stretched with Scale (0.7, 1.2), so everything inside it was squashed too
        // (round slider handles became ovals, labels needed Scale Y 0.59). Now the frame has a fixed
        // size in canvas units and Scale 1 - the same on every screen, because the canvas matches height.
        frame.localScale = Vector3.one;
        frame.anchorMin = frame.anchorMax = frame.pivot = new Vector2(0.5f, 0.5f);
        frame.anchoredPosition = Vector2.zero;
        frame.sizeDelta = new Vector2(1000f, 940f);
        foreach (Transform child in frame) child.localScale = Vector3.one;

        // everything moves INTO the frame, so it scales and moves together with it
        RectTransform Grab(string path)
        {
            Transform t = root.transform.Find(path) ?? frame.Find(path);
            if (t == null) { Debug.LogWarning("SettingsPanel: not found " + path); return null; }
            t.SetParent(frame, false);
            var rt = (RectTransform)t;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            return rt;
        }

        RectTransform title = (RectTransform)frame.Find("Image");
        title.anchorMin = title.anchorMax = new Vector2(0.5f, 0.5f);
        title.pivot = new Vector2(0.5f, 0.5f);
        SizeByHeight(title, 100f);
        title.anchoredPosition = new Vector2(0f, 365f);

        Label(Grab("LabelMusic"), 235f);
        Label(Grab("LabelSounds"), 150f);
        Label(Grab("Effects"), 65f);

        Slider(Grab("Slider"), 235f);
        Slider(Grab("SliderSounds"), 150f);

        RectTransform toggle = Grab("Toggle");
        toggle.pivot = new Vector2(0.5f, 0.5f);
        toggle.sizeDelta = new Vector2(70f, 70f);
        toggle.anchoredPosition = new Vector2(ControlsLeft + 35f, 65f);
        toggle.localScale = Vector3.one;
        var bg = (RectTransform)toggle.Find("Background");
        bg.anchorMin = bg.anchorMax = bg.pivot = new Vector2(0.5f, 0.5f);
        bg.anchoredPosition = Vector2.zero;
        bg.sizeDelta = new Vector2(70f, 70f);

        RectTransform close = Grab("Close");
        RectTransform reset = Grab("Reset (1)");
        foreach (RectTransform b in new[] { close, reset })
        {
            if (b == null) continue;
            b.pivot = new Vector2(0.5f, 0.5f);
            SizeByHeight(b, 100f);
        }
        if (close != null) close.anchoredPosition = new Vector2(-175f, -300f);
        if (reset != null) reset.anchoredPosition = new Vector2(175f, -300f);

        RectTransform extras = Grab("Extras");
        if (extras != null)
        {
            extras.pivot = new Vector2(0.5f, 0.5f);
            extras.anchoredPosition = Vector2.zero;
            extras.sizeDelta = new Vector2(1000f, 600f);
            var so = new SerializedObject(extras.GetComponent<SettingsExtras>());
            so.FindProperty("rowHeight").floatValue = 80f;
            so.FindProperty("pickerLeft").vector2Value = new Vector2(ControlsLeft + 100f, 65f);   // right of the Effects toggle
            so.FindProperty("moreRight").vector2Value = new Vector2(LabelRight, -45f);           // under the Effects label
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
        PrefabUtility.UnloadPrefabContents(root);
        Debug.Log("SettingsPanel: grid layout inside the frame (labels | controls), buttons at the bottom of the frame.");
    }

    static void Label(RectTransform rt, float y)
    {
        if (rt == null) return;
        rt.localScale = Vector3.one;
        rt.pivot = new Vector2(1f, 0.5f);   // right edge on the column line
        rt.GetComponent<Image>().preserveAspect = true;
        SizeByHeight(rt, LabelHeight);
        rt.anchoredPosition = new Vector2(LabelRight, y);
    }

    static void Slider(RectTransform rt, float y)
    {
        if (rt == null) return;
        rt.localScale = Vector3.one;
        rt.pivot = new Vector2(0f, 0.5f);
        rt.sizeDelta = new Vector2(520f, 56f);
        rt.anchoredPosition = new Vector2(ControlsLeft, y);
        // round handle: as wide as the slider is tall (it was 105 wide and 60 taller than the bar)
        var handle = rt.GetComponent<UnityEngine.UI.Slider>()?.handleRect;
        if (handle != null) handle.sizeDelta = new Vector2(56f, 0f);
    }

    static void SizeByHeight(RectTransform rt, float h)
    {
        Sprite s = rt.GetComponent<Image>()?.sprite;
        float w = s != null ? h * s.rect.width / s.rect.height : rt.sizeDelta.x;
        rt.sizeDelta = new Vector2(w, h);
    }

    // The Google Mobile Ads plugin can bring its iOS SDK as a Swift Package instead of a CocoaPod.
    // Then no CocoaPods (and no admin password for Ruby gems) is needed - Xcode downloads the package.
    [MenuItem("Tools/Release/10. iOS: Swift Packages, no CocoaPods")]
    public static void IosUseSwiftPackages()
    {
        int changed = 0;
        foreach (Object o in Resources.FindObjectsOfTypeAll<ScriptableObject>())
        {
            if (o.GetType().Name != "EDMResolverSettings") continue;
            var so = new SerializedObject(o);
            Set(so, "ios.swiftPackageManagerEnabled.value", true);
            Set(so, "ios.podfileGenerationEnabled.value", false);
            Set(so, "ios.autoPodToolInstallInEditor.value", false);
            so.ApplyModifiedPropertiesWithoutUndo();
            var save = o.GetType().GetMethod("Save", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic,
                null, new[] { typeof(bool) }, null);
            save?.Invoke(o, new object[] { true });
            changed++;
        }
        Debug.Log(changed > 0 ? "iOS Resolver: Swift Package Manager ON, Podfile / CocoaPods install OFF." : "EDM settings object not found.");
    }

    static void Set(SerializedObject so, string path, bool value)
    {
        SerializedProperty p = so.FindProperty(path);
        if (p == null) { Debug.LogWarning("EDM setting not found: " + path); return; }
        if (p.propertyType == SerializedPropertyType.Boolean) p.boolValue = value; else p.intValue = value ? 1 : 0;
    }

    [MenuItem("Tools/Release/11. Build iOS Xcode Project")]
    public static void BuildIos()
    {
        string[] scenes = EditorBuildSettings.scenes.Where(sc => sc.enabled).Select(sc => sc.path).ToArray();
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = "Builds/iOS",
            target = BuildTarget.iOS,
            options = BuildOptions.None
        });
        Debug.Log($"[Build] iOS: {report.summary.result}, {report.summary.totalErrors} errors -> {report.summary.outputPath}");
    }

    [MenuItem("Tools/Release/7. Switch Platform to Android")]
    public static void SwitchToAndroid()
    {
        EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
    }

    // Builds Builds/Bala-1.0.0-<code>.aab and .apk. The keystore passwords must be typed in
    // Player Settings > Publishing Settings first (Unity keeps them only until it is closed).
    [MenuItem("Tools/Release/8. Build AAB + APK")]
    public static void BuildAndroid()
    {
        Debug.Log("[Build] active target now: " + EditorUserBuildSettings.activeBuildTarget + " (BuildPlayer switches to Android itself)");
        if (!PlayerSettings.Android.useCustomKeystore || string.IsNullOrEmpty(PlayerSettings.Android.keystorePass))
        {
            Debug.LogError("No keystore / password: Player Settings > Publishing Settings > Custom Keystore, then type both passwords.");
            return;
        }

        Directory.CreateDirectory("Builds");
        string[] scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        string name = "Builds/Bala-" + PlayerSettings.bundleVersion + "-" + PlayerSettings.Android.bundleVersionCode;
        bool oldBundle = EditorUserBuildSettings.buildAppBundle;

        foreach (bool aab in new[] { true, false })
        {
            EditorUserBuildSettings.buildAppBundle = aab;
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = name + (aab ? ".aab" : ".apk"),
                target = BuildTarget.Android,
                options = BuildOptions.None
            });
            Debug.Log($"[Build] {(aab ? "AAB" : "APK")}: {report.summary.result}, {report.summary.totalSize / (1024f * 1024f):F1} MB, {report.summary.totalErrors} errors -> {report.summary.outputPath}");
            if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded) break;
        }
        EditorUserBuildSettings.buildAppBundle = oldBundle;
    }

    // Only for the Profiler "before / after" test. Checked = pooling OFF.
    const string PoolingMenu = "Tools/Release/Pooling OFF (for Profiler 'before' test)";

    [MenuItem(PoolingMenu)]
    static void TogglePooling()
    {
        bool off = !EditorPrefs.GetBool(Pool.EditorKey, false);
        EditorPrefs.SetBool(Pool.EditorKey, off);
        Debug.Log(off ? "Pooling is now OFF - measure 'before', then switch it back ON!" : "Pooling is ON again.");
    }

    [MenuItem(PoolingMenu, true)]
    static bool TogglePoolingCheck()
    {
        Menu.SetChecked(PoolingMenu, EditorPrefs.GetBool(Pool.EditorKey, false));
        return true;
    }

    // ---------- helpers ----------
    static T LoadOrCreate<T>(string path) where T : ScriptableObject
    {
        T asset = AssetDatabase.LoadAssetAtPath<T>(path);
        if (asset != null) return asset;
        if (!AssetDatabase.IsValidFolder(ResourcesFolder)) AssetDatabase.CreateFolder("Assets", "Resources");
        asset = ScriptableObject.CreateInstance<T>();
        AssetDatabase.CreateAsset(asset, path);
        return asset;
    }

    static Sprite LoadSprite(string path)
    {
        return AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().FirstOrDefault();
    }

    // English sprite = a png with exactly this file name, not inside the Lang or Costumes folders
    static Sprite FindSprite(string fileName)
    {
        string path = AssetDatabase.FindAssets(fileName + " t:Texture2D")
            .Select(AssetDatabase.GUIDToAssetPath)
            .Where(p => Path.GetFileNameWithoutExtension(p) == fileName)
            .Where(p => !p.StartsWith(LangFolder) && !p.StartsWith(CostumeFolder))
            .OrderBy(p => p.Length)
            .FirstOrDefault();
        return path != null ? LoadSprite(path) : null;
    }
}

// Every picture in Assets/UI is imported as a crisp pixel-art sprite, so nothing has to be set by hand.
public class UiImportRules : AssetPostprocessor
{
    void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith("Assets/UI/")) return;
        var importer = (TextureImporter)assetImporter;
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.filterMode = FilterMode.Point;
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.npotScale = TextureImporterNPOTScale.None;
    }
}
