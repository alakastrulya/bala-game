using UnityEngine;
using UnityEngine.UI;

// Swaps a button / title picture with the same picture drawn in the current language.
// Added automatically to every Image whose sprite is in the LocLibrary.
[RequireComponent(typeof(Image))]
public class LocalizedImage : MonoBehaviour
{
    public LocLibrary.SpriteSet set;

    Image image;
    RectTransform rect;
    float startWidth;
    bool resizeWidth;

    public void Init(LocLibrary.SpriteSet spriteSet)
    {
        set = spriteSet;
        image = GetComponent<Image>();
        rect = (RectTransform)transform;
        startWidth = rect.sizeDelta.x;

        // Words have different lengths, so the picture can be wider in another language.
        // The width follows the picture, unless a layout group or stretched anchors control it.
        bool stretched = !Mathf.Approximately(rect.anchorMin.x, rect.anchorMax.x);
        bool inLayout = transform.parent != null && transform.parent.GetComponent<LayoutGroup>() != null;
        resizeWidth = !stretched && !inLayout && set.en != null;

        Apply();
    }

    void OnEnable()
    {
        Loc.Changed += Apply;
        if (set != null) Apply();
    }

    void OnDisable()
    {
        Loc.Changed -= Apply;
    }

    public void Apply()
    {
        if (set == null || image == null) return;
        Sprite sprite = set.For(Loc.Index);
        image.sprite = sprite;

        if (resizeWidth && sprite != null)
        {
            float k = sprite.rect.width / set.en.rect.width;
            rect.sizeDelta = new Vector2(startWidth * k, rect.sizeDelta.y);
        }
    }
}
