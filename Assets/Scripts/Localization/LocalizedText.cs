using TMPro;
using UnityEngine;

// Keeps a TMP text in the current language. Added automatically to every scene text
// that is in LocTable, but can also be added by hand (then write the key).
[RequireComponent(typeof(TMP_Text))]
public class LocalizedText : MonoBehaviour
{
    public string key;

    TMP_Text label;
    TMP_FontAsset startFont;
    float startSize;
    bool started;

    void Awake()
    {
        Init();
    }

    void Init()
    {
        if (started) return;
        started = true;
        label = GetComponent<TMP_Text>();
        startFont = label.font;
        startSize = label.fontSize;
    }

    void OnEnable()
    {
        Init();
        Loc.Changed += Apply;
        Apply();
    }

    void OnDisable()
    {
        Loc.Changed -= Apply;
    }

    public void Apply()
    {
        Init();   // can be called on a hidden object, before Awake
        if (string.IsNullOrEmpty(key)) return;
        string text = Loc.T(key);

        // the old font may have no Cyrillic / Kazakh letters -> use the pixel font that has them
        label.font = startFont;
        LocLibrary lib = LocLibrary.Get;
        if (lib != null && lib.font != null && (label.font == null || !label.font.HasCharacters(text)))
            label.font = lib.font;

        // long story texts: Russian is longer than Kazakh, so let it shrink a little to fit
        if (text.Length > 40 && !label.enableAutoSizing)
        {
            label.enableAutoSizing = true;
            label.fontSizeMax = startSize;
            label.fontSizeMin = startSize * 0.6f;
        }

        label.text = text;
    }
}
