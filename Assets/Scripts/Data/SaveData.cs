using System.Collections.Generic;

[System.Serializable]
public class SaveData
{
    public int version = 1;
    public int unlockedLevels = 1;
    public List<int> bestScores = new List<int>();
    public float musicVolume = 1f;
    public float sfxVolume = 1f;
    public bool effectsOn = true;
    public string language = "";      // "" = pick from the phone language on first start
    public int costume = 0;             // 0 = the usual blue chapan
    public int costumesOwned = 1;       // bit mask, bit 0 (the usual costume) is always owned
    public int[] costumeAdsWatched = new int[0];   // rewarded ads already watched for each locked costume
}
