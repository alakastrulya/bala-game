#if UNITY_IOS
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.iOS.Xcode;

// Safety net: the Google Mobile Ads SDK crashes on start if Info.plist has no GADApplicationIdentifier.
// Google's own PListProcessor should add it, but once the iOS build came out without it,
// so after every iOS build this script checks and adds the TEST iOS app ID if it is missing.
public class IosAdMobPlistFix : IPostprocessBuildWithReport
{
    const string TestIosAppId = "ca-app-pub-3940256099942544~1458002511";
    public int callbackOrder => 1000;   // run after the Google plugin

    public void OnPostprocessBuild(BuildReport report)
    {
        if (report.summary.platform != BuildTarget.iOS) return;
        string plistPath = Path.Combine(report.summary.outputPath, "Info.plist");
        if (!File.Exists(plistPath)) return;

        PlistDocument plist = new PlistDocument();
        plist.ReadFromFile(plistPath);
        if (plist.root.values.ContainsKey("GADApplicationIdentifier")) return;

        plist.root.SetString("GADApplicationIdentifier", TestIosAppId);
        File.WriteAllText(plistPath, plist.WriteToString());
        UnityEngine.Debug.Log("IosAdMobPlistFix: added GADApplicationIdentifier (test ID) to Info.plist");
    }
}
#endif
