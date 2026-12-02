using HarmonyLib;

namespace wis.Patches
{
    [HarmonyPatch(typeof(MeetingHud), nameof(MeetingHud.Start))]
    public static class MeetingPatch
    {
        public static void Postfix()
        {
            if (!wis.Core.SettingsPatch.SirenMeetingAlert) return;

            DestroyableSingleton<HudManager>.Instance.Chat.AddChat(
                PlayerControl.LocalPlayer,
                "ピピー！"
            );
        }
    }
}