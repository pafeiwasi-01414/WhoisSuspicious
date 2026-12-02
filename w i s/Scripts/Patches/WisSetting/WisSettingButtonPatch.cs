using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;
using wis;
// WIS設定ボタンを作るやつ
namespace wis.Patches
{
    [HarmonyPatch(typeof(GameSettingMenu), nameof(GameSettingMenu.Start))]
    public static class WisSettingsButtonPatch
    {
        public static void Postfix(GameSettingMenu __instance)
        {
            // WISボタンを作成
            PassiveButton wisButton = Object.Instantiate(
                __instance.GameSettingsButton,
                __instance.GameSettingsButton.transform.parent);

            wisButton.name = "WisButton";

            // ゲーム設定ボタンの下に配置
            wisButton.transform.localPosition =
                __instance.GameSettingsButton.transform.localPosition + new Vector3(0f, -0.5623589f, 0f);

            // テキスト変更
            if (wisButton.buttonText != null)
            {
                var translator = wisButton.buttonText.GetComponent<TextTranslatorTMP>();
                if (translator != null)
                    Object.Destroy(translator);

                wisButton.buttonText.gameObject.SetActive(true);
                wisButton.buttonText.text = "WIS設定";
            }
            // ボタンを押した時
            wisButton.OnClick.RemoveAllListeners();

            wisButton.OnClick.AddListener((System.Action)(() =>
            {
                Debug.Log("[WIS] Open WIS Settings - Start");

                try
                {
                    WisSettingsMenu.Open(__instance);

                    Debug.Log("[WIS] Open WIS Settings - Finished");
                }
                catch (System.Exception ex)
                {
                    Debug.LogError("[WIS] Open Error:\n" + ex);
                }
            }));
        }
    }
}