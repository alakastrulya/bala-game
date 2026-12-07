using System;
using TMPro;
using UnityEngine;

// Filled by Tools > Localization > Fill Library. Lives in Resources, so code finds it alone.
[CreateAssetMenu(menuName = "Bala/Localization Library")]
public class LocLibrary : ScriptableObject
{
    [Serializable]
    public class SpriteSet
    {
        public Sprite en;   // the sprite that is used in the scenes now
        public Sprite ru;
        public Sprite kk;

        public Sprite For(int index)
        {
            Sprite s = index == 1 ? ru : index == 2 ? kk : en;
            return s != null ? s : en;
        }
    }

    [Tooltip("Font with Cyrillic and all Kazakh letters (ә ғ қ ң ө ұ ү һ і)")]
    public TMP_FontAsset font;

    public SpriteSet[] sprites;

    [Header("Sprites for the parts that are built from code")]
    public Sprite langKk;       // language list: "ҚАЗАҚША"
    public Sprite langRu;
    public Sprite langEn;
    public Sprite langPickKk;   // closed drop-down: "ҚАЗАҚША ▼"
    public Sprite langPickRu;
    public Sprite langPickEn;
    public Sprite panelFrame;
    public Sprite arrowLeft;
    public Sprite arrowRight;
    public Sprite lockIcon;

    static LocLibrary instance;

    public static LocLibrary Get
    {
        get
        {
            if (instance == null) instance = Resources.Load<LocLibrary>("LocLibrary");
            return instance;
        }
    }

    public SpriteSet Find(Sprite sprite)
    {
        if (sprite == null || sprites == null) return null;
        foreach (SpriteSet set in sprites)
            if (set.en == sprite || set.ru == sprite || set.kk == sprite) return set;
        return null;
    }

    // "Btn_Select" -> the set whose English sprite is called Btn_Select
    public SpriteSet Find(string englishName)
    {
        if (sprites == null) return null;
        foreach (SpriteSet set in sprites)
            if (set.en != null && (set.en.name == englishName || set.en.texture.name == englishName)) return set;   // old sprites are called Btn_X_0
        return null;
    }
}
