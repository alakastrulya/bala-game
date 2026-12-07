using System;
using System.Collections.Generic;
using UnityEngine;

// All hero costumes. Filled by Tools > Costumes > Fill Library, lives in Resources.
// Every costume has the same sprite names as the usual one (they are recoloured copies of the same sheets),
// so a sprite is swapped by its name: "IMG_1614_3" of the blue chapan -> "IMG_1614_3" of the red one.
[CreateAssetMenu(menuName = "Bala/Costume Library")]
public class CostumeLibrary : ScriptableObject
{
    [Serializable]
    public class Costume
    {
        public string nameKey = "costume_0";   // key in LocTable
        [Min(1)] public int adsToUnlock = 1;   // rewarded ads needed to open it (the last chapan needs 3)
        public Sprite preview;
        public Sprite[] sprites;

        [NonSerialized] Dictionary<string, Sprite> byName;

        public Sprite Find(string spriteName)
        {
            if (byName == null)
            {
                byName = new Dictionary<string, Sprite>();
                foreach (Sprite s in sprites) if (s != null) byName[s.name] = s;
            }
            return byName.TryGetValue(spriteName, out Sprite found) ? found : null;
        }
    }

    public Costume[] costumes;   // [0] = the usual blue chapan

    static CostumeLibrary instance;

    public static CostumeLibrary Get
    {
        get
        {
            if (instance == null) instance = Resources.Load<CostumeLibrary>("CostumeLibrary");
            return instance;
        }
    }

    public int Count => costumes == null ? 0 : costumes.Length;

    public Sprite Swap(int index, Sprite sprite)
    {
        if (sprite == null || index < 0 || index >= Count) return sprite;
        Sprite swapped = costumes[index].Find(sprite.name);
        return swapped != null ? swapped : sprite;
    }

    public bool IsHeroSprite(Sprite sprite)
    {
        return sprite != null && Count > 0 && costumes[0].Find(sprite.name) != null;
    }
}
