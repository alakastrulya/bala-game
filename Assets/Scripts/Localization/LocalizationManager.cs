using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// After every scene load it walks over all texts and pictures (also hidden panels)
// and adds LocalizedText / LocalizedImage where it knows a translation.
// So no scene has to be changed by hand.
public static class LocalizationManager
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Hook()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        LocalizeAll();
    }

    public static void LocalizeAll()
    {
        foreach (TMP_Text label in Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (label.GetComponent<LocalizedText>() != null) continue;
            if (!Loc.TryFindKey(label.text, out string key)) continue;

            LocalizedText lt = label.gameObject.AddComponent<LocalizedText>();
            lt.key = key;
            lt.Apply();
        }

        LocLibrary lib = LocLibrary.Get;
        if (lib == null) return;

        foreach (Image image in Object.FindObjectsByType<Image>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (image.GetComponent<LocalizedImage>() != null) continue;
            LocLibrary.SpriteSet set = lib.Find(image.sprite);
            if (set == null) continue;
            image.gameObject.AddComponent<LocalizedImage>().Init(set);
        }
    }
}
