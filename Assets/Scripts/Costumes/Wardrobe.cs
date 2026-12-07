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

    public static void Open()
    {
        if (instance == null) Build();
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
        var dimRt = dim.rectTransform;
        dimRt.anchorMin = Vector2.zero;
        dimRt.anchorMax = Vector2.one;

        UiBuild.Image("Panel", root, lib != null ? lib.panelFrame : null, new Vector2(0, 30), new Vector2(800, 560));
        UiBuild.LocImage("Title_Wardrobe", root, new Vector2(0, 320), 100);

        w.preview = UiBuild.Image("Preview", root, null, new Vector2(0, 80), new Vector2(240, 300));
        w.lockIcon = UiBuild.Image("Lock", root, lib != null ? lib.lockIcon : null, new Vector2(0, 80), new Vector2(110, 110));

        UiBuild.SpriteButton("Left", root, lib != null ? lib.arrowLeft : null, new Vector2(-290, 80), 110, () => w.Step(-1));
        UiBuild.SpriteButton("Right", root, lib != null ? lib.arrowRight : null, new Vector2(290, 80), 110, () => w.Step(1));

        w.nameText = UiBuild.Text("Name", root, new Vector2(0, -105), new Vector2(680, 60), 34, Ink);
        w.hintText = UiBuild.Text("Hint", root, new Vector2(0, -170), new Vector2(680, 70), 22, Ink);

        w.watchButton = UiBuild.LocButton("Btn_WatchAd", root, new Vector2(-220, -330), 110, w.WatchAd);
        w.selectButton = UiBuild.LocButton("Btn_Select", root, new Vector2(-220, -330), 110, w.Select);
        w.wearingButton = UiBuild.LocButton("Btn_Wearing", root, new Vector2(-220, -330), 110, null);
        w.wearingButton.interactable = false;
        UiBuild.LocButton("Btn_Close", root, new Vector2(220, -330), 110, w.Close);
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
            Loc.Put(hintText, Loc.T(ready ? "costume_locked" : "ad_loading"));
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
        AdsManager.ShowRewarded(() =>
        {
            // the player watched the ad to the end -> only now the costume is given
            SaveSystem.UnlockCostume(costume);
            SaveSystem.SetCostume(costume);
            SaveSystem.Save();
            AudioManager.Play(Sfx.Win);
            shown = costume;
            Refresh();
            Loc.Put(hintText, Loc.T("costume_unlocked"));
        });
    }
}
