using HarmonyLib;
using UnityEngine;
// いったん封印
namespace wis.Patches
{
    [HarmonyPatch(typeof(GameSettingMenu), nameof(GameSettingMenu.Start))]
    public static class SettingDeletePatch
    {
        public static void Postfix(GameSettingMenu __instance)
        {
            // プリセット・役職設定を非表示
            __instance.GamePresetsButton.gameObject.SetActive(false);
           //  __instance.RoleSettingsButton.gameObject.SetActive(false);

            // ゲーム設定ボタンを少し上へ
            __instance.GameSettingsButton.transform.localPosition +=
                new Vector3(0f, 0.5f, 0f);

            // 最初にゲーム設定タブを開く
            __instance.ChangeTab(1, false);
        }
    }
}