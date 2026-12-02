using System.Collections;
using UnityEngine;

// Turns a sprite white for a moment. Needs the HitFlash Shader Graph material (property _FlashAmount).
// A MaterialPropertyBlock changes the value for this one renderer and never creates a new Material.
[RequireComponent(typeof(SpriteRenderer))]
public class HitFlash : MonoBehaviour
{
    const float FadeSpeed = 20f;   // 1 -> 0 in 0.05 s
    static readonly int FlashId = Shader.PropertyToID("_FlashAmount");

    SpriteRenderer sr;
    MaterialPropertyBlock block;

    public bool Supported => sr != null && sr.sharedMaterial != null && sr.sharedMaterial.HasProperty(FlashId);

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        block = new MaterialPropertyBlock();
    }

    public static bool Play(GameObject target, float time)
    {
        if (target == null || target.GetComponent<SpriteRenderer>() == null) return false;
        HitFlash f = target.GetComponent<HitFlash>();
        if (f == null) f = target.AddComponent<HitFlash>();
        if (!f.Supported) return false;
        f.StopAllCoroutines();
        f.StartCoroutine(f.FlashRoutine(time));
        return true;
    }

    IEnumerator FlashRoutine(float time)
    {
        Set(1f);                                    // pure white
        yield return new WaitForSeconds(time);      // scaled: holds longer during hit stop
        for (float a = 1f; a > 0f; a -= Time.deltaTime * FadeSpeed)
        {
            Set(a);
            yield return null;
        }
        Set(0f);
    }

    void OnDisable()
    {
        if (sr != null) Set(0f);
    }

    void Set(float v)
    {
        sr.GetPropertyBlock(block);
        block.SetFloat(FlashId, v);
        sr.SetPropertyBlock(block);
    }
}
