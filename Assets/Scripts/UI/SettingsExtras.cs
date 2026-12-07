using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Put on an empty object inside a Settings panel (Main Menu and pause).
// It builds two rows in the middle of its rectangle:
//   [LANGUAGE]  [ҚАЗ] [РУС] [ENG]
//   [PRIVACY]  [CONSENT]          <- "Consent" only when the law asks for it (UMP)
[RequireComponent(typeof(RectTransform))]
public class SettingsExtras : MonoBehaviour
{
    public const string PrivacyPolicyUrl = "https://alakastrulya.github.io/bala-game/privacy.html";
    const float Gap = 16f;

    [SerializeField] float rowHeight = 80f;
    [Tooltip("Labels end here (right edge), the same column as MUSIC / SOUNDS / EFFECTS")]
    [SerializeField] float labelRight = -150f;
    [Tooltip("Buttons start here (left edge), the same column as the sliders")]
    [SerializeField] float controlsLeft = -120f;
    [SerializeField] float languageY = -50f;
    [SerializeField] float privacyY = -135f;

    readonly Dictionary<string, Image> langButtons = new Dictionary<string, Image>();
    RectTransform label;
    RectTransform privacy;
    RectTransform consent;
    bool built;

    void Start()
    {
        Build();
        Refresh();
    }

    void OnEnable()
    {
        Loc.Changed += Refresh;
        AdsManager.StateChanged += Refresh;
        if (built) Refresh();
    }

    void OnDisable()
    {
        Loc.Changed -= Refresh;
        AdsManager.StateChanged -= Refresh;
    }

    void Build()
    {
        if (built) return;
        built = true;
        LocLibrary lib = LocLibrary.Get;
        if (lib == null) return;

        float h = rowHeight;
        label = UiBuild.LocImage("Label_Language", transform, Vector2.zero, h * 0.75f).rectTransform;
        label.pivot = new Vector2(1f, 0.5f);   // grows to the left when the word is longer

        string[] codes = { "kk", "ru", "en" };
        Sprite[] sprites = { lib.langKk, lib.langRu, lib.langEn };
        for (int i = 0; i < codes.Length; i++)
        {
            string code = codes[i];
            Button b = UiBuild.SpriteButton("Lang_" + code, transform, sprites[i], Vector2.zero, h * 0.7f, () => Loc.Set(code));
            langButtons[code] = b.GetComponent<Image>();
        }

        privacy = (RectTransform)UiBuild.LocButton("Btn_Privacy", transform, Vector2.zero, h * 0.75f,
            () => Application.OpenURL(PrivacyPolicyUrl)).transform;
        consent = (RectTransform)UiBuild.LocButton("Btn_Consent", transform, Vector2.zero, h * 0.75f,
            AdsManager.ShowPrivacyOptions).transform;
    }

    void Refresh()
    {
        if (!built || label == null) return;

        consent.gameObject.SetActive(AdsManager.PrivacyOptionsRequired);

        // pictures first get their new language (and width), then they are placed in rows
        foreach (LocalizedImage li in GetComponentsInChildren<LocalizedImage>(true)) li.Apply();

        // language: label right-aligned in the label column, buttons from the controls column
        label.anchoredPosition = new Vector2(labelRight, languageY);
        float x = controlsLeft;
        foreach (string code in new[] { "kk", "ru", "en" })
        {
            RectTransform r = langButtons[code].rectTransform;
            r.anchoredPosition = new Vector2(x + r.sizeDelta.x / 2f, languageY);
            x += r.sizeDelta.x + Gap;
        }

        // privacy + consent: centred under everything
        var bottom = new List<RectTransform> { privacy };
        if (consent.gameObject.activeSelf) bottom.Add(consent);
        PlaceRow(bottom, new Vector2(0f, privacyY));

        foreach (KeyValuePair<string, Image> pair in langButtons)
            pair.Value.color = pair.Key == Loc.Lang ? Color.white : new Color(1f, 1f, 1f, 0.45f);
    }

    static void PlaceRow(List<RectTransform> items, Vector2 centre)
    {
        float total = -Gap;
        foreach (RectTransform r in items) total += r.sizeDelta.x + Gap;

        float x = centre.x - total / 2f;
        foreach (RectTransform r in items)
        {
            r.anchoredPosition = new Vector2(x + r.sizeDelta.x / 2f, centre.y);
            x += r.sizeDelta.x + Gap;
        }
    }
}
