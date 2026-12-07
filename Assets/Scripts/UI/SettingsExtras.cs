using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Put on an empty object inside a Settings panel (Main Menu and pause). It builds one row:
//   [ҚАЗАҚША ▼]  [ТАҒЫ...]
// The first button opens a small drop-down list of languages,
// the second opens the "Ads and data" window (privacy policy + ad consent).
[RequireComponent(typeof(RectTransform))]
public class SettingsExtras : MonoBehaviour
{
    public const string PrivacyPolicyUrl = "https://alakastrulya.github.io/bala-game/privacy.html";
    const float Gap = 24f;
    static readonly string[] Codes = { "kk", "ru", "en" };

    [SerializeField] float rowHeight = 80f;
    [SerializeField] float rowY = -50f;

    Image picker;
    RectTransform advanced;
    GameObject dropdown;   // the open list (with an invisible layer that closes it on an outside tap)
    bool built;

    void Start()
    {
        Build();
        Refresh();
    }

    void OnEnable()
    {
        Loc.Changed += Refresh;
        if (built) Refresh();
    }

    void OnDisable()
    {
        Loc.Changed -= Refresh;
        CloseDropdown();
    }

    void Build()
    {
        if (built) return;
        built = true;
        if (LocLibrary.Get == null) return;

        float h = rowHeight * 0.8f;
        picker = UiBuild.SpriteButton("LanguagePicker", transform, null, Vector2.zero, h, ToggleDropdown).GetComponent<Image>();
        advanced = (RectTransform)UiBuild.LocButton("Btn_Advanced", transform, Vector2.zero, h, AdvancedSettings.Open).transform;
    }

    void Refresh()
    {
        if (!built || picker == null) return;

        // picker shows the current language: "ҚАЗАҚША ▼"
        LocLibrary lib = LocLibrary.Get;
        picker.sprite = Pick(lib.langPickKk, lib.langPickRu, lib.langPickEn, Loc.Lang);
        float h = picker.rectTransform.sizeDelta.y;
        if (picker.sprite != null)
            picker.rectTransform.sizeDelta = new Vector2(h * picker.sprite.rect.width / picker.sprite.rect.height, h);

        advanced.GetComponent<LocalizedImage>()?.Apply();

        // [picker] [more...] centred in one row
        RectTransform p = picker.rectTransform;
        float total = p.sizeDelta.x + Gap + advanced.sizeDelta.x;
        p.anchoredPosition = new Vector2(-total / 2f + p.sizeDelta.x / 2f, rowY);
        advanced.anchoredPosition = new Vector2(total / 2f - advanced.sizeDelta.x / 2f, rowY);
    }

    static Sprite Pick(Sprite kk, Sprite ru, Sprite en, string code)
    {
        return code == "kk" ? kk : code == "ru" ? ru : en;
    }

    // ---------- drop-down ----------
    void ToggleDropdown()
    {
        if (dropdown != null) { CloseDropdown(); return; }

        Canvas canvas = GetComponentInParent<Canvas>().rootCanvas;
        LocLibrary lib = LocLibrary.Get;

        // invisible full-screen layer: a tap anywhere outside the list closes it
        dropdown = new GameObject("LanguageDropdown", typeof(RectTransform), typeof(Image), typeof(Button));
        var layer = (RectTransform)dropdown.transform;
        layer.SetParent(canvas.transform, false);
        layer.anchorMin = Vector2.zero;
        layer.anchorMax = Vector2.one;
        layer.offsetMin = layer.offsetMax = Vector2.zero;
        dropdown.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.001f);
        dropdown.GetComponent<Button>().onClick.AddListener(CloseDropdown);
        layer.SetAsLastSibling();

        // the list starts right under the picker, in the picker's own size
        RectTransform p = picker.rectTransform;
        Vector2 size = p.sizeDelta * p.lossyScale.x / canvas.transform.lossyScale.x;
        Vector3 local = layer.InverseTransformPoint(p.position);
        float step = size.y + 6f;

        for (int i = 0; i < Codes.Length; i++)
        {
            string code = Codes[i];
            Sprite s = Pick(lib.langKk, lib.langRu, lib.langEn, code);
            Button option = UiBuild.SpriteButton("Option_" + code, layer, s, Vector2.zero, size.y, () =>
            {
                Loc.Set(code);
                CloseDropdown();
            });
            var rt = (RectTransform)option.transform;
            rt.sizeDelta = size;
            rt.anchoredPosition = new Vector2(local.x, local.y - step * (i + 1));
            if (code == Loc.Lang) option.GetComponent<Image>().color = new Color(1f, 0.92f, 0.7f);   // current one is warmer
        }
    }

    void CloseDropdown()
    {
        if (dropdown != null) Destroy(dropdown);
        dropdown = null;
    }
}
