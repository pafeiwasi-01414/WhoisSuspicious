using HarmonyLib;
using UnityEngine;
using System.Collections.Generic;
/// 触れないでおいて
namespace wis.Roles.Crewmate
{
    [HarmonyPatch(typeof(HudManager), nameof(HudManager.Update))]
    public static class Siren
    {
        // サイレン一覧
        public static List<byte> Sirens = new();

        static float timer = 0f;

        // サイレンか判定
        public static bool IsSiren(PlayerControl player)
        {
            return Sirens.Contains(player.PlayerId);
        }

        public static void Postfix()
        {
            if (PlayerControl.LocalPlayer == null) return;

            // 自分がサイレンじゃない
            if (!IsSiren(PlayerControl.LocalPlayer))
                return;

            if (!AmongUsClient.Instance.GameState.Equals(
                InnerNet.InnerNetClient.GameStates.Started))
                return;

            timer += Time.deltaTime;

            if (timer >= 10f)
            {
                timer = 0f;

                Debug.Log("[wis] Siren Tick!");
            }
        }
    }
}