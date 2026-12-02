using HarmonyLib;
using UnityEngine;
// クラスの名前からわかるだろ？
namespace wis.Commands
{
    [HarmonyPatch(typeof(KeyboardJoystick), nameof(KeyboardJoystick.Update))]
    public static class EndGame
    {
        public static void Postfix()
        {
            if (PlayerControl.LocalPlayer == null) return;
            if (!AmongUsClient.Instance.AmHost) return;

            bool bothShift =
                Input.GetKey(KeyCode.LeftShift) &&
                Input.GetKey(KeyCode.RightShift);

            // 両Shift + M
            // 廃村
            if (bothShift && Input.GetKeyDown(KeyCode.M))
            {
                Debug.Log("[wis] End Game");

                if (GameManager.Instance == null) return;

                // ゲーム進行停止
                GameManager.Instance.enabled = false;

                // 廃村
                GameManager.Instance.RpcEndGame(
                    GameOverReason.ImpostorDisconnect,
                    false
                );
            }
        }
    }
}