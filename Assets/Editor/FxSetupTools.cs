using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Tools > FX > Create Effects: makes the particle prefabs, two particle materials,
// the post-processing profile and Assets/Resources/FxLibrary.asset with the values from lecture 13.
// Run it once, then tune everything by hand in the Inspector.
public static class FxSetupTools
{
    const string Folder = "Assets/FX";
    const string LibraryPath = "Assets/Resources/FxLibrary.asset";
    const int SortingOrder = 50;   // above the characters

    [MenuItem("Tools/FX/Create Effects")]
    static void CreateAll()
    {
        if (!AssetDatabase.IsValidFolder(Folder)) AssetDatabase.CreateFolder("Assets", "FX");

        Material additive = MakeMaterial("FX_Additive", true);   // bright glowing sparks
        Material alpha = MakeMaterial("FX_Alpha", false);        // dust and confetti

        FxLibrary lib = AssetDatabase.LoadAssetAtPath<FxLibrary>(LibraryPath);
        if (lib == null)
        {
            lib = ScriptableObject.CreateInstance<FxLibrary>();
            AssetDatabase.CreateAsset(lib, LibraryPath);
        }

        // name, material, burst count, lifetime, speed, size, colours, shape, gravity
        lib.hitSpark = Make(new Fx("FX_HitSpark", additive, 16, 0.2f, 0.4f, 4f, 8f, 0.06f, 0.14f,
            new Color(1f, 0.97f, 0.8f), new Color(1f, 0.6f, 0.15f), Shape.Circle, 1f));
        lib.enemyDeath = Make(new Fx("FX_EnemyDeath", alpha, 24, 0.35f, 0.6f, 2f, 5f, 0.12f, 0.26f,
            new Color(1f, 1f, 1f, 0.9f), new Color(0.85f, 0.78f, 0.65f, 0.9f), Shape.Circle, -0.2f));
        lib.coinSparkle = Make(new Fx("FX_CoinSparkle", additive, 14, 0.3f, 0.5f, 1.5f, 3.5f, 0.06f, 0.12f,
            new Color(1f, 0.9f, 0.3f), new Color(1f, 1f, 0.75f), Shape.ConeUp, -0.3f));
        lib.heal = Make(new Fx("FX_Heal", additive, 12, 0.5f, 0.8f, 1f, 2.5f, 0.08f, 0.16f,
            new Color(1f, 0.45f, 0.85f), new Color(0.8f, 0.5f, 1f), Shape.ConeUp, -0.4f));
        lib.playerHurt = Make(new Fx("FX_PlayerHurt", additive, 14, 0.2f, 0.4f, 3f, 6f, 0.06f, 0.14f,
            new Color(1f, 0.25f, 0.2f), new Color(1f, 0.6f, 0.3f), Shape.Circle, 1f));
        lib.landDust = Make(new Fx("FX_LandDust", alpha, 8, 0.25f, 0.4f, 1f, 2f, 0.1f, 0.2f,
            new Color(0.85f, 0.75f, 0.55f, 0.8f), new Color(0.7f, 0.6f, 0.45f, 0.8f), Shape.Sideways, -0.05f));
        lib.explosion = Make(new Fx("FX_Explosion", additive, 30, 0.3f, 0.6f, 4f, 9f, 0.1f, 0.25f,
            new Color(1f, 0.85f, 0.3f), new Color(1f, 0.35f, 0.1f), Shape.Circle, 0.6f));
        Fx confetti = new Fx("FX_Confetti", alpha, 40, 1.2f, 1.8f, 6f, 10f, 0.1f, 0.18f,
            new Color(1f, 0.8f, 0.1f), new Color(0.1f, 0.6f, 0.95f), Shape.ConeUp, 1f);
        confetti.unscaled = true;   // the Level Complete panel sets Time.timeScale = 0
        confetti.maxParticles = 60;
        lib.confetti = Make(confetti);

        lib.postProfile = MakeProfile();

        EditorUtility.SetDirty(lib);
        AssetDatabase.SaveAssets();
        Selection.activeObject = lib;
        Debug.Log("FX created in " + Folder + " and " + LibraryPath);
    }

    enum Shape { Circle, ConeUp, Sideways }

    class Fx
    {
        public string name;
        public Material mat;
        public int count;
        public float lifeMin, lifeMax, speedMin, speedMax, sizeMin, sizeMax, gravity;
        public Color a, b;
        public Shape shape;
        public bool unscaled;
        public int maxParticles = 50;

        public Fx(string name, Material mat, int count, float lifeMin, float lifeMax, float speedMin, float speedMax,
            float sizeMin, float sizeMax, Color a, Color b, Shape shape, float gravity)
        {
            this.name = name; this.mat = mat; this.count = count;
            this.lifeMin = lifeMin; this.lifeMax = lifeMax; this.speedMin = speedMin; this.speedMax = speedMax;
            this.sizeMin = sizeMin; this.sizeMax = sizeMax; this.a = a; this.b = b; this.shape = shape; this.gravity = gravity;
        }
    }

    static ParticleSystem Make(Fx fx)
    {
        GameObject go = new GameObject(fx.name);
        ParticleSystem ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        ParticleSystem.MainModule main = ps.main;
        main.duration = 0.5f;
        main.loop = false;                                         // a hit happens once
        main.playOnAwake = true;
        main.startLifetime = new ParticleSystem.MinMaxCurve(fx.lifeMin, fx.lifeMax);
        main.startSpeed = new ParticleSystem.MinMaxCurve(fx.speedMin, fx.speedMax);
        main.startSize = new ParticleSystem.MinMaxCurve(fx.sizeMin, fx.sizeMax);
        main.startColor = new ParticleSystem.MinMaxGradient(fx.a, fx.b);
        main.gravityModifier = fx.gravity;
        main.maxParticles = fx.maxParticles;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.stopAction = ParticleSystemStopAction.Destroy;       // deletes itself when the last particle dies
        main.useUnscaledTime = fx.unscaled;

        ParticleSystem.EmissionModule em = ps.emission;
        em.rateOverTime = 0f;
        em.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)fx.count) });   // all at the moment of contact

        ParticleSystem.ShapeModule sh = ps.shape;
        sh.enabled = true;
        switch (fx.shape)
        {
            case Shape.Circle:      // flat ring in the 2D plane: all directions
                sh.shapeType = ParticleSystemShapeType.Circle;
                sh.radius = 0.1f;
                break;
            case Shape.ConeUp:      // spray upwards
                sh.shapeType = ParticleSystemShapeType.Cone;
                sh.angle = 25f;
                sh.radius = 0.1f;
                sh.rotation = new Vector3(-90f, 0f, 0f);
                break;
            case Shape.Sideways:    // dust at the feet: left and right along the ground
                sh.shapeType = ParticleSystemShapeType.Circle;
                sh.radius = 0.2f;
                sh.arc = 180f;
                sh.radiusThickness = 0f;
                break;
        }

        ParticleSystem.ColorOverLifetimeModule col = ps.colorOverLifetime;
        col.enabled = true;
        Gradient fade = new Gradient();
        fade.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 0.5f), new GradientAlphaKey(0f, 1f) });
        col.color = fade;                                          // alpha 255 -> 0: fades out, no popping

        ParticleSystem.SizeOverLifetimeModule size = ps.sizeOverLifetime;
        size.enabled = true;
        size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0f));   // shrinks as it dies

        ParticleSystemRenderer r = go.GetComponent<ParticleSystemRenderer>();
        r.sharedMaterial = fx.mat;
        r.sortingOrder = SortingOrder;

        string path = Folder + "/" + fx.name + ".prefab";
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
        Object.DestroyImmediate(go);
        return prefab.GetComponent<ParticleSystem>();
    }

    static Material MakeMaterial(string name, bool additive)
    {
        string path = Folder + "/" + name + ".mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m != null) return m;

        Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        if (shader == null) shader = Shader.Find("Sprites/Default");
        m = new Material(shader);

        // Surface Type: Transparent, Blending Mode: Additive or Alpha
        m.SetFloat("_Surface", 1f);
        m.SetFloat("_Blend", additive ? 2f : 0f);
        m.SetOverrideTag("RenderType", "Transparent");
        m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
        m.SetFloat("_DstBlend", additive ? (float)BlendMode.One : (float)BlendMode.OneMinusSrcAlpha);
        m.SetFloat("_SrcBlendAlpha", (float)BlendMode.One);
        m.SetFloat("_DstBlendAlpha", additive ? (float)BlendMode.One : (float)BlendMode.OneMinusSrcAlpha);
        m.SetFloat("_ZWrite", 0f);
        m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        m.renderQueue = (int)RenderQueue.Transparent;

        AssetDatabase.CreateAsset(m, path);
        return m;
    }

    static VolumeProfile MakeProfile()
    {
        string path = Folder + "/PostFX_Profile.asset";
        VolumeProfile old = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
        if (old != null) return old;   // keep your own tuning

        VolumeProfile profile = ScriptableObject.CreateInstance<VolumeProfile>();
        AssetDatabase.CreateAsset(profile, path);

        // light mobile values from the lecture
        Bloom bloom = profile.Add<Bloom>();
        bloom.threshold.Override(1f);       // only pixels brighter than the art glow: sparks and the white flash
        bloom.intensity.Override(0.5f);
        bloom.highQualityFiltering.Override(false);
        bloom.downscale.Override(BloomDownscaleMode.Quarter);

        ColorAdjustments color = profile.Add<ColorAdjustments>();
        color.contrast.Override(12f);
        color.saturation.Override(8f);
        color.colorFilter.Override(new Color(1f, 0.96f, 0.9f));   // light warm steppe tint

        Vignette vignette = profile.Add<Vignette>();
        vignette.intensity.Override(0.25f);
        vignette.smoothness.Override(0.4f);

        foreach (VolumeComponent c in profile.components)
        {
            c.name = c.GetType().Name;
            AssetDatabase.AddObjectToAsset(c, profile);   // overrides live inside the profile asset
        }
        EditorUtility.SetDirty(profile);
        return profile;
    }
}
