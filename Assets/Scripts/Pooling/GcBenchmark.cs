#if UNITY_EDITOR || DEVELOPMENT_BUILD
using Unity.Profiling;
using UnityEngine;

// Test helper for the pooling "before / after" measurement (Editor and development builds only).
// Shoots asyks as fast as the cooldown allows for 15 s and logs how much garbage (GC Alloc) was made.
public class GcBenchmark : MonoBehaviour
{
    const float Duration = 15f;

    ProfilerRecorder gcRecorder;
    Shooter shooter;
    float endTime;
    long totalBytes;
    long maxFrame;
    int frames;
    int createdAtStart;

    public static void Run()
    {
        var go = new GameObject("GcBenchmark");
        DontDestroyOnLoad(go);   // keeps measuring if the player dies and the level restarts
        go.AddComponent<GcBenchmark>();
    }

    void Start()
    {
        shooter = FindFirstObjectByType<Shooter>();
        gcRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame");
        endTime = Time.unscaledTime + Duration;
        createdAtStart = Pool.Created;
        Debug.Log("[GcBenchmark] start, pooling " + (Pool.Enabled ? "ON" : "OFF"));
    }

    void Update()
    {
        if (shooter == null) shooter = FindFirstObjectByType<Shooter>();
        if (shooter != null) shooter.Shoot();

        if (frames > 0)   // the first frame includes the start of the test itself
        {
            long bytes = gcRecorder.LastValue;
            totalBytes += bytes;
            if (bytes > maxFrame) maxFrame = bytes;
        }
        frames++;

        if (Time.unscaledTime >= endTime)
        {
            Debug.Log($"[GcBenchmark] pooling {(Pool.Enabled ? "ON" : "OFF")}: {frames} frames, GC Alloc total {totalBytes / 1024f:F1} KB, " +
                      $"average {totalBytes / (float)frames:F0} B/frame, biggest frame {maxFrame} B, objects instantiated {Pool.Created - createdAtStart}");
            Destroy(gameObject);
        }
    }

    void OnDestroy()
    {
        gcRecorder.Dispose();
    }
}
#endif
