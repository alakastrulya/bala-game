using UnityEngine;
using System.Collections;

public class Spawner : MonoBehaviour
{
    public Hazard[] prefabs;
    public GameObject warningPrefab;
    public Boss boss;

    [SerializeField] BossStats stats;

    public float minX = -8f;
    public float maxX = 8f;
    public float spawnY = 6f;
    public float markerY = 0f;

    void Start()
    {
        if (stats == null && boss != null) stats = boss.Stats;
        StartCoroutine(SpawnLoop());
    }

    IEnumerator SpawnLoop()
    {
        yield return new WaitForSeconds(stats.spawnStartDelay);

        while (boss == null || !boss.IsDead)
        {
            yield return StartCoroutine(SpawnWithWarning());

            float wait = (boss != null && boss.IsPhaseTwo) ? stats.spawnIntervalPhase2 : stats.spawnInterval;
            yield return new WaitForSeconds(wait);
        }
    }

    IEnumerator SpawnWithWarning()
    {
        if (prefabs.Length == 0) yield break;

        float x = Random.Range(minX, maxX);

        if (boss != null)
        {
            int tries = 0;
            while (Mathf.Abs(x - boss.transform.position.x) < 2f && tries < 10)
            {
                x = Random.Range(minX, maxX);
                tries++;
            }
        }

        GameObject warning = null;
        if (warningPrefab != null)
        {
            warning = Pool.Spawn(warningPrefab, new Vector3(x, markerY, 0), Quaternion.identity);
        }

        yield return new WaitForSeconds(stats.spawnWarnTime);

        if (warning != null) Pool.Despawn(warning);

        Hazard randomPrefab = prefabs[Random.Range(0, prefabs.Length)];
        Pool.Spawn(randomPrefab, new Vector3(x, spawnY, 0), Quaternion.identity);
    }
}