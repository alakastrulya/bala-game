using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Small helpers to build UI from code in the same wood style as the rest of the game.
public static class UiBuild
{
    public static RectTransform Rect(string name, Transform parent, Vector2 pos, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform));
        var rt = (RectTransform)go.transform;
        rt.SetParent(parent, false);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        return rt;
    }

    public static Canvas OverlayCanvas(string name, int order)
    {
        var go = new GameObject(name, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = order;
        var scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 1f;   // same as the game's menus
        return canvas;
    }

    public static Image Image(string name, Transform parent, Sprite sprite, Vector2 pos, Vector2 size)
    {
        RectTransform rt = Rect(name, parent, pos, size);
        var img = rt.gameObject.AddComponent<Image>();
        img.sprite = sprite;
        img.preserveAspect = true;
        return img;
    }

    // A picture button whose height is fixed; the width follows the sprite's shape.
    public static Button SpriteButton(string name, Transform parent, Sprite sprite, Vector2 pos, float height, UnityAction onClick)
    {
        float width = sprite != null ? height * sprite.rect.width / sprite.rect.height : height * 3f;
        Image img = Image(name, parent, sprite, pos, new Vector2(width, height));
        var button = img.gameObject.AddComponent<Button>();
        if (onClick != null) button.onClick.AddListener(onClick);
        return button;
    }

    // Same, but the sprite changes with the language (English sprite name, e.g. "Btn_Select").
    public static Button LocButton(string englishSprite, Transform parent, Vector2 pos, float height, UnityAction onClick)
    {
        LocLibrary.SpriteSet set = LocLibrary.Get != null ? LocLibrary.Get.Find(englishSprite) : null;
        Button b = SpriteButton(englishSprite, parent, set != null ? set.en : null, pos, height, onClick);
        if (set != null) b.gameObject.AddComponent<LocalizedImage>().Init(set);
        return b;
    }

    public static Image LocImage(string englishSprite, Transform parent, Vector2 pos, float height)
    {
        LocLibrary.SpriteSet set = LocLibrary.Get != null ? LocLibrary.Get.Find(englishSprite) : null;
        Sprite s = set != null ? set.en : null;
        float width = s != null ? height * s.rect.width / s.rect.height : height * 3f;
        Image img = Image(englishSprite, parent, s, pos, new Vector2(width, height));
        if (set != null) img.gameObject.AddComponent<LocalizedImage>().Init(set);
        return img;
    }

    public static TMP_Text Text(string name, Transform parent, Vector2 pos, Vector2 size, float fontSize, Color color)
    {
        RectTransform rt = Rect(name, parent, pos, size);
        var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
        if (LocLibrary.Get != null && LocLibrary.Get.font != null) t.font = LocLibrary.Get.font;
        t.fontSize = fontSize;
        t.color = color;
        t.alignment = TextAlignmentOptions.Center;
        t.textWrappingMode = TextWrappingModes.Normal;
        t.raycastTarget = false;
        return t;
    }
}
