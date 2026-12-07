using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.SceneManagement;

// One ObjectPool per prefab. Pool.Spawn instead of Instantiate, Pool.Despawn instead of Destroy.
// Bullets, seeds, syringes, falling items, warning marks and particles go through here,
// so after the first few seconds a level creates no new objects and gives no garbage.
public static class Pool
{
    const int DefaultCapacity = 8;
    const int MaxSize = 64;   // more than this at once are simply destroyed

    static readonly Dictionary<GameObject, ObjectPool<GameObject>> pools = new Dictionary<GameObject, ObjectPool<GameObject>>();
    static bool hooked;

    public static int Created { get; private set; }   // how many objects were really instantiated (debug, both modes)

    // false = old way (Instantiate / Destroy), only to measure "before pooling" in the Profiler.
    // Switch it in Unity: Tools > Release > Pooling ON-OFF (for testing).
    public static bool Enabled = true;
    public const string EditorKey = "Bala.PoolingOff";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetOnPlay()
    {
        pools.Clear();
        hooked = false;
        Created = 0;
#if UNITY_EDITOR
        Enabled = !UnityEditor.EditorPrefs.GetBool(EditorKey, false);
        if (!Enabled) Debug.LogWarning("Pooling is OFF (Tools > Release > Pooling ON-OFF). Only for the 'before' Profiler test!");
#endif
    }

    public static T Spawn<T>(T prefab, Vector3 position, Quaternion rotation) where T : Component
    {
        if (prefab == null) return null;
        return Spawn(prefab.gameObject, position, rotation).GetComponent<T>();
    }

    public static GameObject Spawn(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        if (prefab == null) return null;
        if (!Enabled) { Created++; return Object.Instantiate(prefab, position, rotation); }   // "before pooling" mode
        Hook();

        if (!pools.TryGetValue(prefab, out ObjectPool<GameObject> pool))
        {
            pool = CreatePool(prefab);
            pools.Add(prefab, pool);
        }

        GameObject obj = pool.Get();
        obj.transform.SetPositionAndRotation(position, rotation);
        obj.GetComponent<PooledObject>().OnSpawned();
        obj.SetActive(true);
        return obj;
    }

    // Works for any object: a pooled one goes back to its pool, a normal one is destroyed.
    public static void Despawn(GameObject obj, float delay = 0f)
    {
        if (obj == null) return;
        PooledObject pooled = obj.GetComponent<PooledObject>();
        if (pooled == null) Object.Destroy(obj, delay);
        else pooled.Release(delay);
    }

    static ObjectPool<GameObject> CreatePool(GameObject prefab)
    {
        ObjectPool<GameObject> pool = null;
        pool = new ObjectPool<GameObject>(
            createFunc: () =>
            {
                GameObject obj = Object.Instantiate(prefab);
                obj.SetActive(false);
                obj.AddComponent<PooledObject>().Init(pool);
                Created++;
                return obj;
            },
            actionOnGet: null,
            actionOnRelease: obj => obj.SetActive(false),
            actionOnDestroy: obj => { if (obj != null) Object.Destroy(obj); },
            collectionCheck: false,
            defaultCapacity: DefaultCapacity,
            maxSize: MaxSize);
        return pool;
    }

    static void Hook()
    {
        if (hooked) return;
        hooked = true;
        SceneManager.sceneLoaded += (scene, mode) => Clear();
    }

    // The objects lived in the old scene and are gone with it, so the pools start empty again.
    static void Clear()
    {
        foreach (ObjectPool<GameObject> pool in pools.Values) pool.Clear();
        pools.Clear();
    }
}
