using HarmonyLib;
using UnityEngine;

namespace wis.Core
{
    [HarmonyPatch(typeof(HudManager), nameof(HudManager.Update))]
    public static class DevMenu
    {
        public static bool DevMenuOpen = false;

        // 選択中
        public static int SelectedIndex = 0;

        // ページ
        public static int PageIndex = 0;

        public static void Postfix()
        {
            // 右ALTで開閉
            if (Input.GetKeyDown(KeyCode.RightAlt))
            {
                DevMenuOpen = !DevMenuOpen;

                Debug.Log("[wis] DevMenu : " + DevMenuOpen);
            }

            // 閉じてる時
            if (!DevMenuOpen)
            {
                if (PlayerControl.LocalPlayer != null)
                    PlayerControl.LocalPlayer.moveable = true;

                return;
            }

            // 動けなくする
            if (PlayerControl.LocalPlayer != null)
                PlayerControl.LocalPlayer.moveable = false;

            // ↓
            if (Input.GetKeyDown(KeyCode.DownArrow))
            {
                SelectedIndex++;
            }

            // ↑
            if (Input.GetKeyDown(KeyCode.UpArrow))
            {
                SelectedIndex--;
            }

            // 範囲
            if (SelectedIndex < 0)
                SelectedIndex = 0;

            if (SelectedIndex > 2)
                SelectedIndex = 2;

            // →
            if (Input.GetKeyDown(KeyCode.RightArrow))
            {
                PageIndex++;
            }

            // ←
            if (Input.GetKeyDown(KeyCode.LeftArrow))
            {
                PageIndex--;
            }

            // ページ範囲
            if (PageIndex < 0)
                PageIndex = 0;

            if (PageIndex > 2)
                PageIndex = 2;

            // Uで変更
            if (Input.GetKeyDown(KeyCode.U))
            {
                if (PageIndex == 0)
                {
                    // Siren Alert
                    if (SelectedIndex == 0)
                    {
                        SettingsPatch.SirenMeetingAlert =
                            !SettingsPatch.SirenMeetingAlert;
                    }

                    // Is Siren
                    if (SelectedIndex == 1)
                    {
                        byte id = PlayerControl.LocalPlayer.PlayerId;

                        if (wis.Roles.Crewmate.Siren.Sirens.Contains(id))
                        {
                            wis.Roles.Crewmate.Siren.Sirens.Remove(id);
                        }
                        else
                        {
                            wis.Roles.Crewmate.Siren.Sirens.Add(id);
                        }
                    }
                    }
            }

            // 表示
            string text = "[wis DEV MENU]\n";

            // ページ名
            if (PageIndex == 0)
                text += "[一般]\n";

            if (PageIndex == 1)
                text += "[ろーる]\n";

            if (PageIndex == 2)
                text += "[でばっぐ]\n";

            // Generalページ
            if (PageIndex == 0)
            {
                text +=
                    (SelectedIndex == 0 ? "> " : "  ") +
                    "Siren Alert : " +
                    (SettingsPatch.SirenMeetingAlert ? "ON" : "OFF");

                text += "\n";

                text +=
                    (SelectedIndex == 1 ? "> " : "  ") +
                    "Is Siren : " +
                    (wis.Roles.Crewmate.Siren.IsSiren(PlayerControl.LocalPlayer) ? "YES" : "NO");
            }

            DestroyableSingleton<HudManager>.Instance
                .TaskPanel.taskText.text = text;
        }
    }
}