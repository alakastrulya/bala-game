using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Put on an empty object inside a Settings panel (Main Menu and pause). It adds two buttons:
//   ӘСЕРЛЕР [x]  [ҚАЗАҚША ▼]     <- language picker right of the Effects toggle, opens a drop-down
//   [ТАҒЫ...]                    <- under the Effects label, opens the "Ads and data" window
// The drop-down falls into the empty space under the picker, so it covers no other button.
[RequireComponent(typeof(RectTransform))]
public class SettingsExtras : MonoBehaviour
{
    public const string PrivacyPolicyUrl = "https://alakastrulya.github.io/bala-game/privacy.html";
    const float Gap = 24f;
    static readonly string[] Codes = { "kk", "ru", "en" };

    [SerializeField] float rowHeight = 80f;
    [Tooltip("Left edge and centre height of the language picker")]
    [SerializeField] Vector2 pickerLeft = new Vector2(-20f, 65f);
    [Tooltip("Right edge and centre height of the MORE... button")]
    [SerializeField] Vector2 moreRight = new Vector2(-150f, -45f);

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

        RectTransform p = picker.rectTransform;
        p.anchoredPosition = new Vector2(pickerLeft.x + p.sizeDelta.x / 2f, pickerLeft.y);
        advanced.anchoredPosition = new Vector2(moreRight.x - advanced.sizeDelta.x / 2f, moreRight.y);
    }

    static Sprite Pick(Sprite kk, Sprite ru, Sprite en, string code)
    {
        return code == "kk" ? kk : code == "ru" ? ru : en;
    }

    // ---------- drop-down ----------
    // Opens like a small pop-up: the languages sit on their own board under the picker,
    // and buttons of the panel that would be under the board are hidden while it is open.
    static readonly Color Border = new Color32(74, 42, 18, 255);
    static readonly Color Board = new Color32(244, 231, 204, 255);

    void ToggleDropdown()
    {
        if (dropdown != null) { CloseDropdown(); return; }

        Canvas canvas = GetComponentInParent<Canvas>().rootCanvas;
        LocLibrary lib = LocLibrary.Get;

        // dark layer over everything: a tap anywhere outside the list closes it
        dropdown = new GameObject("LanguageDropdown", typeof(RectTransform), typeof(Image), typeof(Button));
        var layer = (RectTransform)dropdown.transform;
        layer.SetParent(canvas.transform, false);
        layer.anchorMin = Vector2.zero;
        layer.anchorMax = Vector2.one;
        layer.offsetMin = layer.offsetMax = Vector2.zero;
        dropdown.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.001f);   // invisible, only catches taps
        dropdown.GetComponent<Button>().transition = Selectable.Transition.None;
        dropdown.GetComponent<Button>().onClick.AddListener(CloseDropdown);
        layer.SetAsLastSibling();

        RectTransform p = picker.rectTransform;
        Vector2 size = p.sizeDelta * p.lossyScale.x / canvas.transform.lossyScale.x;
        Vector3 centre = layer.InverseTransformPoint(p.position);

        // the picker itself is drawn again on top of the dark layer, so it stays bright
        Button top = UiBuild.SpriteButton("Picker", layer, picker.sprite, Vector2.zero, size.y, CloseDropdown);
        ((RectTransform)top.transform).sizeDelta = size;
        ((RectTransform)top.transform).anchoredPosition = centre;

        // board under the picker with the three languages
        const float pad = 14f, gap = 8f;
        float boardH = pad * 2 + Codes.Length * size.y + (Codes.Length - 1) * gap;
        Vector2 boardPos = new Vector2(centre.x, centre.y - size.y / 2f - 8f - boardH / 2f);
        RectTransform border = MakeRect("Border", layer, boardPos, new Vector2(size.x + pad * 2 + 8f, boardH + 8f), Border);
        HideButtonsUnder(border);
        MakeRect("Board", layer, boardPos, new Vector2(size.x + pad * 2, boardH), Board);

        float y = boardPos.y + boardH / 2f - pad - size.y / 2f;
        foreach (string code in Codes)
        {
            string c = code;
            Sprite s = Pick(lib.langKk, lib.langRu, lib.langEn, c);
            Button option = UiBuild.SpriteButton("Option_" + c, layer, s, Vector2.zero, size.y, () =>
            {
                Loc.Set(c);
                CloseDropdown();
            });
            var rt = (RectTransform)option.transform;
            rt.sizeDelta = size;
            rt.anchoredPosition = new Vector2(centre.x, y);
            if (c == Loc.Lang) option.GetComponent<Image>().color = new Color(1f, 0.9f, 0.65f);   // current language is warmer
            y -= size.y + gap;
        }
    }

    static RectTransform MakeRect(string name, Transform parent, Vector2 pos, Vector2 size, Color color)
    {
        Image img = UiBuild.Image(name, parent, null, pos, size);
        img.preserveAspect = false;
        img.color = color;
        img.raycastTarget = true;   // taps on the board do not close the list
        return img.rectTransform;
    }

    readonly List<GameObject> hiddenUnderBoard = new List<GameObject>();

    // e.g. "Close" / "Reset" under the list: hidden while the list is open, so nothing overlaps
    void HideButtonsUnder(RectTransform board)
    {
        Rect area = WorldRect(board);
        Transform panel = transform.parent;
        foreach (Button b in panel.GetComponentsInChildren<Button>())
        {
            if (b.transform.IsChildOf(transform)) continue;   // our own picker / more...
            if (!WorldRect((RectTransform)b.transform).Overlaps(area)) continue;
            b.gameObject.SetActive(false);
            hiddenUnderBoard.Add(b.gameObject);
        }
    }

    static Rect WorldRect(RectTransform rt)
    {
        var c = new Vector3[4];
        rt.GetWorldCorners(c);
        return new Rect(c[0].x, c[0].y, c[2].x - c[0].x, c[2].y - c[0].y);
    }

    void CloseDropdown()
    {
        if (dropdown != null) Destroy(dropdown);
        dropdown = null;
        foreach (GameObject go in hiddenUnderBoard) if (go != null) go.SetActive(true);
        hiddenUnderBoard.Clear();
    }
}
