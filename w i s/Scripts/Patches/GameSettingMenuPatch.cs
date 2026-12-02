using HarmonyLib;
using UnityEngine.Events;

// カーソル動かすだけで消えちゃったよ俺の彼女（？）
namespace wis
{
    [HarmonyPatch(typeof(GameSettingMenu), nameof(GameSettingMenu.Start))]
    public static class GameSettingMenuButtonPatch
    {
        public static void Postfix(GameSettingMenu __instance)
        {
            // 通常のゲーム設定ボタン
            if (__instance.GameSettingsButton != null)
            {
                __instance.GameSettingsButton.OnClick.AddListener(
                    (UnityAction)WisSettingsMenu.DestroyMenu
                );
            }

            // 役職設定ボタン
            if (__instance.RoleSettingsButton != null)
            {
                __instance.RoleSettingsButton.OnClick.AddListener(
                    (UnityAction)WisSettingsMenu.DestroyMenu
                );
            }
        }
    }
}
