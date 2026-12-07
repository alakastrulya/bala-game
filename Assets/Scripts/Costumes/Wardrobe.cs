using TMPro;
using UnityEngine;
using UnityEngine.UI;

// The costume window. Built from code the first time it is opened (Main Menu -> Costumes).
// A locked costume is opened ONLY in the rewarded-ad callback, after the ad was watched to the end.
public class Wardrobe : MonoBehaviour
{
    static readonly Color Ink = new Color32(74, 42, 18, 255);

    static Wardrobe instance;

    int shown;   // which costume is on the screen now
    Image preview;
    Image lockIcon;
    TMP_Text nameText;
    TMP_Text hintText;
    Button watchButton;
    Button selectButton;
    Button wearingButton;

    readonly System.Collections.Generic.List<GameObject> hiddenButtons = new System.Collections.Generic.List<GameObject>();

    public static void Open()
    {
        if (instance == null) Build();
        // the menu buttons behind the window are hidden while it is open (the background stays)
        GameObject menu = GameObject.Find("MainPanel");
        if (menu != null)
            foreach (Transform child in menu.transform)
                if (child.name.StartsWith("Btn_") && child.gameObject.activeSelf)
                {
                    child.gameObject.SetActive(false);
                    instance.hiddenButtons.Add(child.gameObject);
                }
        instance.shown = SaveSystem.Data.costume;
        instance.gameObject.SetActive(true);
        instance.Refresh();
    }

    public void Close()
    {
        gameObject.SetActive(false);
    }

    void OnEnable()
    {
        AdsManager.StateChanged += Refresh;
        Loc.Changed += Refresh;
    }

    void OnDisable()
    {
        AdsManager.StateChanged -= Refresh;
        Loc.Changed -= Refresh;
        foreach (GameObject b in hiddenButtons) if (b != null) b.SetActive(true);
        hiddenButtons.Clear();
    }

    void OnDestroy()
    {
        if (instance == this) instance = null;
    }

    static void Build()
    {
        LocLibrary lib = LocLibrary.Get;
        Canvas canvas = UiBuild.OverlayCanvas("Wardrobe", 50);
        var w = canvas.gameObject.AddComponent<Wardrobe>();
        instance = w;
        Transform root = canvas.transform;

        // dark background that also blocks taps on the menu behind
        Image dim = UiBuild.Image("Dim", root, null, Vector2.zero, Vector2.zero);
        dim.preserveAspect = false;
        dim.color = new Color(0f, 0f, 0f, 0.6f);
        dim.raycastTarget = true;
        var dimRt = dim.rectTransform;
        dimRt.anchorMin = Vector2.zero;
        dimRt.anchorMax = Vector2.one;

        // Everything is placed in canvas units; the canvas matches the screen height,
        // so the window looks the same on every phone and on iPad.
        UiBuild.Image("Panel", root, lib != null ? lib.panelFrame : null, new Vector2(0, 60), new Vector2(780, 520));
        UiBuild.LocImage("Title_Wardrobe", root, new Vector2(0, 345), 96);

        w.preview = UiBuild.Image("Preview", root, null, new Vector2(0, 140), new Vector2(200, 230));
        w.lockIcon = UiBuild.Image("Lock", root, lib != null ? lib.lockIcon : null, new Vector2(0, 130), new Vector2(84, 84));

        UiBuild.SpriteButton("Left", root, lib != null ? lib.arrowLeft : null, new Vector2(-260, 140), 96, () => w.Step(-1));
        UiBuild.SpriteButton("Right", root, lib != null ? lib.arrowRight : null, new Vector2(260, 140), 96, () => w.Step(1));

        // name and hint get their own boxes inside the cream area; long Kazakh / Russian lines shrink to fit
        w.nameText = UiBuild.Text("Name", root, new Vector2(0, -5), new Vector2(560, 50), 30, Ink);
        w.nameText.enableAutoSizing = true;
        w.nameText.fontSizeMin = 18;
        w.nameText.fontSizeMax = 30;
        w.hintText = UiBuild.Text("Hint", root, new Vector2(0, -75), new Vector2(520, 70), 20, Ink);
        w.hintText.enableAutoSizing = true;
        w.hintText.fontSizeMin = 12;
        w.hintText.fontSizeMax = 20;

        w.watchButton = UiBuild.LocButton("Btn_WatchAd", root, new Vector2(-190, -300), 96, w.WatchAd);
        w.selectButton = UiBuild.LocButton("Btn_Select", root, new Vector2(-190, -300), 96, w.Select);
        w.wearingButton = UiBuild.LocButton("Btn_Wearing", root, new Vector2(-190, -300), 96, null);
        w.wearingButton.interactable = false;
        UiBuild.LocButton("Btn_Close", root, new Vector2(190, -300), 96, w.Close);
    }

    void Step(int dir)
    {
        int count = CostumeLibrary.Get != null ? CostumeLibrary.Get.Count : 0;
        if (count == 0) return;
        shown = (shown + dir + count) % count;
        Refresh();
    }

    void Refresh()
    {
        CostumeLibrary lib = CostumeLibrary.Get;
        if (lib == null || lib.Count == 0 || preview == null) return;

        CostumeLibrary.Costume c = lib.costumes[shown];
        bool owned = SaveSystem.OwnsCostume(shown);
        bool wearing = owned && SaveSystem.Data.costume == shown;

        preview.sprite = c.preview;
        preview.color = owned ? Color.white : new Color(0.35f, 0.35f, 0.35f, 1f);
        lockIcon.gameObject.SetActive(!owned);
        Loc.Put(nameText, Loc.T(c.nameKey));

        watchButton.gameObject.SetActive(!owned);
        selectButton.gameObject.SetActive(owned && !wearing);
        wearingButton.gameObject.SetActive(wearing);

        if (owned) Loc.Put(hintText, "");
        else
        {
            bool ready = AdsManager.RewardedReady;
            watchButton.interactable = ready;
            int need = Mathf.Max(1, c.adsToUnlock);
            int watched = SaveSystem.CostumeAdsWatched(shown);
            string text = !ready ? Loc.T("ad_loading")
                        : need == 1 ? Loc.T("costume_locked")
                        : Loc.F("costume_locked_many", need, watched);
            Loc.Put(hintText, text);
        }
    }

    void Select()
    {
        SaveSystem.SetCostume(shown);
        SaveSystem.Save();
        Refresh();
    }

    void WatchAd()
    {
        int costume = shown;
        int need = Mathf.Max(1, CostumeLibrary.Get.costumes[costume].adsToUnlock);
        AdsManager.ShowRewarded(() =>
        {
            // the player watched the ad to the end -> only now it counts
            int watched = SaveSystem.AddCostumeAd(costume);
            shown = costume;
            if (watched >= need)
            {
                SaveSystem.UnlockCostume(costume);
                SaveSystem.SetCostume(costume);
                SaveSystem.Save();
                AudioManager.Play(Sfx.Win);
                Refresh();
                Loc.Put(hintText, Loc.T("costume_unlocked"));
            }
            else
            {
                SaveSystem.Save();
                AudioManager.Play(Sfx.Coin);   // one step closer
                Refresh();
            }
        });
    }
}
