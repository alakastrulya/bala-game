using UnityEngine;
using UnityEngine.Rendering;

// All effect settings in one asset: Assets/Resources/FxLibrary.asset
[CreateAssetMenu(fileName = "FxLibrary", menuName = "Game/FX Library")]
public class FxLibrary : ScriptableObject
{
    [Header("Particles (Looping off, Stop Action: Destroy)")]
    public ParticleSystem hitSpark;
    public ParticleSystem enemyDeath;
    public ParticleSystem coinSparkle;
    public ParticleSystem heal;
    public ParticleSystem playerHurt;
    public ParticleSystem landDust;
    public ParticleSystem explosion;
    public ParticleSystem confetti;

    [Header("Post-processing (Bloom, Color Adjustments, Vignette)")]
    public VolumeProfile postProfile;

    [Header("Hit flash (Shader Graph, _FlashAmount)")]
    public float flashTime = 0.08f;

    [Header("Hit stop, seconds of Time.timeScale = 0")]
    public float hitStopEnemy = 0.04f;
    public float hitStopKill = 0.06f;
    public float hitStopHurt = 0.06f;

    [Header("Screen shake")]
    public float shakeTime = 0.2f;
    public float shakeHurt = 0.15f;
    public float shakeKill = 0.08f;
    public float shakeBoss = 0.1f;
    public float shakeExplosion = 0.3f;

    [Header("Other")]
    public float landSpeed = 4f;        // landing faster than this makes dust
    public int targetFrameRate = 60;    // phones run at 30 by default
    public bool showFps = true;         // FPS counter on levels: proof of 30+ FPS on the phone
}
