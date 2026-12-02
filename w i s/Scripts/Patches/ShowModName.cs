using HarmonyLib;
using TMPro;
using UnityEngine;
using wis.Core;
// いろいろ
namespace wis.Patches
{
    [HarmonyPatch(typeof(VersionShower), nameof(VersionShower.Start))]
    public static class ShowModName
    {
        public static void Postfix(VersionShower __instance)
        {
            var text = Object.Instantiate(__instance.text);

            text.transform.SetParent(__instance.transform, false);
            text.transform.localPosition += new Vector3(3.0f, 0f, 0f);

            text.text =
                $"{ColorManager.GetColoredText(WisConfig.PluginName.Value, WisConfig.PluginColor.Value)} v{Main.PluginVersion}";

            text.alignment = TextAlignmentOptions.Right;
        }
    }
}