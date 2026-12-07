using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Put on the hero automatically. The Animator sets the usual sprite every frame,
// and right after it (LateUpdate) this script puts the same frame of the chosen costume.
public class CostumeSkin : MonoBehaviour
{
    SpriteRenderer sr;
    Sprite lastSet;
    int lastCostume = -1;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Hook()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        CostumeLibrary lib = CostumeLibrary.Get;
        if (lib == null || lib.Count == 0) return;

        foreach (Player2D player in Object.FindObjectsByType<Player2D>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (player.GetComponent<CostumeSkin>() == null) player.gameObject.AddComponent<CostumeSkin>();

        // pictures of Miras in the story scenes wear the costume too
        foreach (Image image in Object.FindObjectsByType<Image>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (lib.IsHeroSprite(image.sprite)) image.sprite = lib.Swap(SaveSystem.Data.costume, image.sprite);

        foreach (SpriteRenderer r in Object.FindObjectsByType<SpriteRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (r.GetComponentInParent<Player2D>() == null && lib.IsHeroSprite(r.sprite))
                r.sprite = lib.Swap(SaveSystem.Data.costume, r.sprite);
    }

    void Awake()
    {
        sr = GetComponentInChildren<SpriteRenderer>();
    }

    void LateUpdate()
    {
        if (sr == null) return;
        int costume = SaveSystem.Data.costume;
        Sprite current = sr.sprite;
        if (current == lastSet && costume == lastCostume) return;   // nothing new this frame

        lastSet = CostumeLibrary.Get.Swap(costume, current);
        lastCostume = costume;
        sr.sprite = lastSet;
    }
}
