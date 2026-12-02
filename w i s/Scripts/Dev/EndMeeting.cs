using HarmonyLib;
using UnityEngine;

namespace wis.Commands
{
    [HarmonyPatch(typeof(KeyboardJoystick), nameof(KeyboardJoystick.Update))]
    public static class EndMeeting
    {
        public static void Postfix()
        {
            if (PlayerControl.LocalPlayer == null) return;
            if (!AmongUsClient.Instance.AmHost) return;

            bool bothShift =
                Input.GetKey(KeyCode.LeftShift) &&
                Input.GetKey(KeyCode.RightShift);

            // 両Shift + H
            if (bothShift && Input.GetKeyDown(KeyCode.H))
            {
                if (MeetingHud.Instance == null) return;

                Debug.Log("[wis] Force Skip Meeting");

                // 全員スキップ扱い
                MeetingHud.VoterState[] states =
                {
    new MeetingHud.VoterState()
};

                MeetingHud.Instance.RpcVotingComplete(
                    states,
                    PlayerControl.LocalPlayer.Data,
                    true
                );
            }
        }
    }
}