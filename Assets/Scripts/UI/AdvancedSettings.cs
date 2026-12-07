using TMPro;
using UnityEngine;
using UnityEngine.UI;

// "Ads and data" window, opened from Settings > MORE...
// A short explanation, the privacy policy link and the ad consent form (UMP).
public class AdvancedSettings : MonoBehaviour
{
    static readonly Color Ink = new Color32(74, 42, 18, 255);
    static AdvancedSettings instance;

    TMP_Text info;
    TMP_Text consentNote;
    Button consentButton;

    public static void Open()
    {
        if (instance == null) Build();
        instance.gameObject.SetActive(true);
        instance.Refresh();
    }

    public void Close()
    {
        gameObject.SetActive(false);
    }

    void OnEnable()
    {
        Loc.Changed += Refresh;
        AdsManager.StateChanged += Refresh;
    }

    void OnDisable()
    {
        Loc.Changed -= Refresh;
        AdsManager.StateChanged -= Refresh;
    }

    void OnDestroy()
    {
        if (instance == this) instance = null;
    }

    static void Build()
    {
        LocLibrary lib = LocLibrary.Get;
        Canvas canvas = UiBuild.OverlayCanvas("AdvancedSettings", 60);   // above the pause / settings panels
        var w = canvas.gameObject.AddComponent<AdvancedSettings>();
        instance = w;
        Transform root = canvas.transform;

        Image dim = UiBuild.Image("Dim", root, null, Vector2.zero, Vector2.zero);
        dim.preserveAspect = false;
        dim.color = new Color(0f, 0f, 0f, 0.6f);
        dim.rectTransform.anchorMin = Vector2.zero;
        dim.rectTransform.anchorMax = Vector2.one;

        UiBuild.Image("Panel", root, lib != null ? lib.panelFrame : null, new Vector2(0, 0), new Vector2(980, 760));
        UiBuild.LocImage("Title_Advanced", root, new Vector2(0, 300), 96);

        w.info = UiBuild.Text("Info", root, new Vector2(0, 95), new Vector2(760, 280), 22, Ink);
        w.info.enableAutoSizing = true;
        w.info.fontSizeMin = 14;
        w.info.fontSizeMax = 22;
        w.info.alignment = TextAlignmentOptions.Left;

        UiBuild.LocButton("Btn_Privacy", root, new Vector2(-170, -110), 84, () => Application.OpenURL(SettingsExtras.PrivacyPolicyUrl));
        w.consentButton = UiBuild.LocButton("Btn_Consent", root, new Vector2(170, -110), 84, AdsManager.ShowPrivacyOptions);
        w.consentNote = UiBuild.Text("ConsentNote", root, new Vector2(170, -110), new Vector2(380, 84), 16, Ink);

        UiBuild.LocButton("Btn_Close", root, new Vector2(0, -260), 100, w.Close);
    }

    void Refresh()
    {
        if (info == null) return;
        Loc.Put(info, Loc.T("privacy_info"));

        // the consent button only exists where the law asks for it (EU, UK...); elsewhere a short note
        bool required = AdsManager.PrivacyOptionsRequired;
        consentButton.gameObject.SetActive(required);
        consentNote.gameObject.SetActive(!required);
        Loc.Put(consentNote, Loc.T("consent_not_needed"));
    }
}
