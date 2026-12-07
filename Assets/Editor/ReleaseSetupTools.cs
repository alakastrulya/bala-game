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
    static readonly string[] CostumeOrder = { "Red", "Green", "Purple" };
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
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android) { Debug.LogError("Switch to Android first (step 7)."); return; }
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
