using System;
using System.IO;
using UnityEngine;

public static class SaveSystem
{
    const string FileName = "save.json";
    const int CurrentVersion = 1;

    static SaveData data;

    public static bool LoadFailed { get; private set; }

    public static string FilePath => Path.Combine(Application.persistentDataPath, FileName);

    public static SaveData Data
    {
        get
        {
            if (data == null) data = Load();
            return data;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetOnPlay()
    {
        data = null;
        LoadFailed = false;
    }

    static SaveData Load()
    {
        try
        {
            if (!File.Exists(FilePath)) return new SaveData();

            string json = File.ReadAllText(FilePath);
            SaveData loaded = JsonUtility.FromJson<SaveData>(json);
            if (loaded == null || loaded.version != CurrentVersion)
            {
                LoadFailed = true;
                return new SaveData();
            }

            loaded.unlockedLevels = Mathf.Max(1, loaded.unlockedLevels);
            if (!json.Contains("\"sfxVolume\"")) loaded.sfxVolume = 1f;   // save from week 11
            if (!json.Contains("\"effectsOn\"")) loaded.effectsOn = true;  // save from week 12
            if (loaded.language == null) loaded.language = "";            // saves from week 13
            loaded.costumesOwned |= 1;
            if (loaded.costumeAdsWatched == null) loaded.costumeAdsWatched = new int[0];
            if (loaded.costume < 0 || loaded.costume > 30 || (loaded.costumesOwned & (1 << loaded.costume)) == 0) loaded.costume = 0;
            loaded.musicVolume = Mathf.Clamp01(loaded.musicVolume);
            loaded.sfxVolume = Mathf.Clamp01(loaded.sfxVolume);
            if (loaded.bestScores == null) loaded.bestScores = new System.Collections.Generic.List<int>();
            return loaded;
        }
        catch (Exception e)
        {
            Debug.LogWarning("Save file is broken, using defaults. " + e.Message);
            LoadFailed = true;
            return new SaveData();
        }
    }

    public static void Save()
    {
        try
        {
            string temp = Path.Combine(Application.persistentDataPath, "save.tmp");
            File.WriteAllText(temp, JsonUtility.ToJson(Data, true));

            if (File.Exists(FilePath)) File.Replace(temp, FilePath, null);
            else File.Move(temp, FilePath);
        }
        catch (Exception e)
        {
            Debug.LogWarning("Could not save. " + e.Message);
        }
    }

    public static bool IsUnlocked(int levelIndex)
    {
        return levelIndex < Data.unlockedLevels;
    }

    public static int BestScore(int levelIndex)
    {
        return levelIndex < Data.bestScores.Count ? Data.bestScores[levelIndex] : 0;
    }

    public static void CompleteLevel(int levelIndex, int score)
    {
        while (Data.bestScores.Count <= levelIndex) Data.bestScores.Add(0);
        if (score > Data.bestScores[levelIndex]) Data.bestScores[levelIndex] = score;

        Data.unlockedLevels = Mathf.Max(Data.unlockedLevels, levelIndex + 2);
        Save();
    }

    public static void SetMusicVolume(float volume)
    {
        Data.musicVolume = Mathf.Clamp01(volume);
    }

    public static void SetSfxVolume(float volume)
    {
        Data.sfxVolume = Mathf.Clamp01(volume);
    }

    public static void SetEffectsOn(bool on)
    {
        Data.effectsOn = on;
    }

    public static void SetLanguage(string code)
    {
        Data.language = code;
    }

    public static bool OwnsCostume(int index)
    {
        return index >= 0 && index < 31 && (Data.costumesOwned & (1 << index)) != 0;
    }

    public static void UnlockCostume(int index)
    {
        Data.costumesOwned |= 1 << index;
    }

    // Some costumes need several rewarded ads. Each ad counts only for the costume it was watched for.
    public static int CostumeAdsWatched(int index)
    {
        int[] a = Data.costumeAdsWatched;
        return a != null && index >= 0 && index < a.Length ? a[index] : 0;
    }

    public static int AddCostumeAd(int index)
    {
        int[] a = Data.costumeAdsWatched ?? new int[0];
        if (a.Length <= index) System.Array.Resize(ref a, index + 1);
        a[index]++;
        Data.costumeAdsWatched = a;
        return a[index];
    }

    public static void SetCostume(int index)
    {
        if (OwnsCostume(index)) Data.costume = index;
    }

    public static void AcknowledgeLoadFailed()
    {
        LoadFailed = false;
    }

    public static void ResetProgress()
    {
        float music = Data.musicVolume;
        float sfx = Data.sfxVolume;
        bool effects = Data.effectsOn;
        string language = Data.language;
        int costume = Data.costume;
        int owned = Data.costumesOwned;   // costumes were earned by watching ads - a reset keeps them
        int[] adsWatched = Data.costumeAdsWatched;
        data = new SaveData();
        data.musicVolume = music;
        data.sfxVolume = sfx;
        data.effectsOn = effects;
        data.language = language;
        data.costume = costume;
        data.costumesOwned = owned;
        data.costumeAdsWatched = adsWatched;
        Save();
    }
}
