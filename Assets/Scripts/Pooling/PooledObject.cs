using System.Collections;
using UnityEngine;
using UnityEngine.Pool;

// Added automatically by Pool to every object it creates. Do not add it by hand.
public class PooledObject : MonoBehaviour
{
    IObjectPool<GameObject> pool;
    bool inPool = true;
    ParticleSystem particles;
    TrailRenderer[] trails;

    public void Init(IObjectPool<GameObject> owner)
    {
        pool = owner;
        particles = GetComponent<ParticleSystem>();
        trails = GetComponentsInChildren<TrailRenderer>(true);

        if (particles != null)
        {
            // the prefab says "Stop Action: Destroy"; in a pool the effect goes back instead
            var main = particles.main;
            main.stopAction = ParticleSystemStopAction.Callback;
        }
    }

    public void OnSpawned()
    {
        inPool = false;
        foreach (TrailRenderer t in trails) t.Clear();
    }

    public void Release(float delay)
    {
        if (inPool) return;   // already returned, ignore a second call
        if (delay > 0f && gameObject.activeInHierarchy) StartCoroutine(ReleaseLater(delay));
        else ReleaseNow();
    }

    // SetActive(false) stops this coroutine, so an object that was returned early
    // never gets a late "return" from its previous life.
    IEnumerator ReleaseLater(float delay)
    {
        yield return new WaitForSeconds(delay);
        ReleaseNow();
    }

    void ReleaseNow()
    {
        if (inPool) return;
        inPool = true;
        StopAllCoroutines();
        pool.Release(gameObject);
    }

    void OnParticleSystemStopped()
    {
        Release(0f);
    }
}
