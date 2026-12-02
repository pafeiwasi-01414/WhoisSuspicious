using HarmonyLib;
using UnityEngine;

namespace wis.Core
{
    [HarmonyPatch(typeof(HudManager), nameof(HudManager.Update))]
    public static class SettingsPatch
    {
        public static bool SirenMeetingAlert = true;

        public static void Postfix()
        {
            if (Input.GetKey(KeyCode.RightAlt) && Input.GetKeyDown(KeyCode.U))
            {
                SirenMeetingAlert = !SirenMeetingAlert;

                Debug.Log("[wis] SirenMeetingAlert : " + SirenMeetingAlert);
            }
        }
    }
}