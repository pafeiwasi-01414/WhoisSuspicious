using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using System.Reflection;
using wis;
using wis.Core;


// バージョンを更新する際はしたのやつ
[BepInPlugin("com.wis", "Who is suspicious", "1.0.4.0")]
public class Main : BasePlugin
{
    public const string PluginName = "Who is Suspicious";
    public const string PluginVersion = "1.0.4.0";

    public override void Load()
    {
        WisConfig.Load(Config);

        WisFiles.CreateFiles();

        VersionManager.Load();
        UnityEngine.Debug.Log($"Current Version: {VersionManager.CurrentVersion}");

        foreach (var name in Assembly.GetExecutingAssembly().GetManifestResourceNames())
        {
            UnityEngine.Debug.Log($"Resource: {name}");
        }

        new Harmony("com.wis").PatchAll();
        UnityEngine.Debug.Log("[WIS] Harmony patched.");
    }
}