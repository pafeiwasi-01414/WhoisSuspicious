using HarmonyLib;
using UnityEngine;
using UnityEngine.Events;
using w_i_s;
using WhoIsSuspicious;
// wisの設定メニューを作るやつ
namespace wis
{
    public static class WisSettingsMenu
    {
        private static GameObject wisMenu;
        public static StringOption BaseOption;

        private static void OnPresetButtonClicked()
        {
            Debug.Log("[WIS] プリセット設定 clicked!");
        }
        public static void CreateMenu(GameSettingMenu gameSettingMenu)
        {
            Debug.Log("[WIS] Create START");

            if (wisMenu != null)
                return;

            if (gameSettingMenu == null)
            {
                Debug.LogError("[WIS] GameSettingMenu == null");
                return;
            }

            if (wisMenu != null)
            {
                Object.Destroy(wisMenu);
                wisMenu = null;
            }

            RolesSettingsMenu roles = gameSettingMenu.RoleSettingsTab;

            if (roles == null)
            {
                Debug.LogError("[WIS] RoleSettingsTab == null");
                return;
            }

            // RoleSettingsTabを複製
            GameObject rolesMenuObject = Object.Instantiate(
                roles.gameObject,
                roles.transform.parent
            );
            Debug.Log("[WIS] RolesSettingsMenu clone OK");

            Debug.Log(
            $"[WIS] Created clone: {rolesMenuObject.name} " +
            $"ID={rolesMenuObject.GetInstanceID()}"
            );

            rolesMenuObject.name = "WisSettingsMenu";

            Transform menuTransform = rolesMenuObject.transform;

            RolesSettingsMenu copiedRoles =
            rolesMenuObject.GetComponent<RolesSettingsMenu>();

            if (copiedRoles != null)
            {
                copiedRoles.enabled = false;
            }

            // ロールカテゴリーボタンを削除
            Transform headerButtons =
                menuTransform.Find("HeaderButtons");

            if (headerButtons != null)
            {
                Object.Destroy(headerButtons.gameObject);
            }

            // Gradientは不要
            Transform gradient = menuTransform.Find("Gradient");

            gradient?.gameObject.SetActive(false);

            // Scroller
            Transform scrollerTransform =
                menuTransform.Find("Scroller");

            if (scrollerTransform == null)
            {
                Debug.LogError("[WIS] Scroller not found");
                Object.Destroy(rolesMenuObject);
                return;
            }

            Scroller scrollBar =
                scrollerTransform.GetComponent<Scroller>();

            if (scrollBar == null)
            {
                Debug.LogError("[WIS] Scroller component not found");
                Object.Destroy(rolesMenuObject);
                return;
            }
            // 中身を全部削除
            if (scrollBar.Inner != null)
            {
                scrollBar.Inner.DestroyChildren();
                scrollBar.ContentYBounds = new(0f, 0f);
            }

            // スクロールバー関連を同じ親にする
            Transform scrollbarTrack =
                menuTransform.Find("UI_ScrollbarTrack");

            scrollbarTrack?.SetParent(menuTransform);

            Transform scrollbar =
                menuTransform.Find("UI_Scrollbar");

            scrollbar?.SetParent(menuTransform);

            wisMenu = rolesMenuObject;
            rolesMenuObject.SetActive(false);

            Debug.Log("[WIS] WIS menu created");

            // BaseOptionを取得
            string path =
                "Main Camera/PlayerOptionsMenu(Clone)/MainArea/GAME SETTINGS TAB/Scroller/SliderInner/GameOption_String(Clone)";

            GameObject found = GameObject.Find(path);

            Debug.Log($"[WIS] BaseOption GameObject found: {found != null}");

            if (found != null)
            {
                BaseOption = found.GetComponent<StringOption>();
            }

            Debug.Log($"[WIS] BaseOption component found: {BaseOption != null}");

            // 設定項目を生成
            CreateOption();
        }
        public static void Open(GameSettingMenu gameSettingMenu)
        {
            if (gameSettingMenu == null) return;

            if (wisMenu == null)
                CreateMenu(gameSettingMenu);
            // 元の設定画面を隠す
            gameSettingMenu.GameSettingsTab?.gameObject.SetActive(false);

            gameSettingMenu.RoleSettingsTab?.gameObject.SetActive(false);

            // WISを表示
            wisMenu.SetActive(true);
        }
        public static bool IsOpen()
        {
            return wisMenu != null && wisMenu.activeSelf;
        }
        public static void Close()
        {
            wisMenu?.SetActive(false);
        }
        public static void DestroyMenu()
        {
            if (wisMenu != null)
            {
                Debug.Log(
                    $"[WIS] Destroying WIS menu: " +
                    $"{wisMenu.name} ID={wisMenu.GetInstanceID()}"
                );

                Object.Destroy(wisMenu);
                wisMenu = null;
            }
            else
            {
                Debug.Log("[WIS] DestroyMenu: wisMenu is already null");
            }
        }

        public static StringOption GetTeamplate()
        {
            var template = Object.Instantiate(BaseOption);

            template.stringOptionName =
                AmongUs.GameOptions.Int32OptionNames.TaskBarMode;

            template.OnValueChanged =
                new System.Action<OptionBehaviour>((o) => { });

            return template;
        }

        public static void CreateOption()
        {
            Debug.Log($"[WIS] wisMenu null: {wisMenu == null}");
            Debug.Log($"[WIS] BaseOption null: {BaseOption == null}");

            if (wisMenu == null || BaseOption == null)
            {
                Debug.LogError("[WIS] Menu or BaseOption is null");
                return;
            }

            Transform scrollerTransform =
                wisMenu.transform.Find("Scroller");

            if (scrollerTransform == null)
                return;

            Scroller scroller =
                scrollerTransform.GetComponent<Scroller>();

            if (scroller == null || scroller.Inner == null)
                return;

            // StringOptionを複製
            StringOption option = GetTeamplate();

            // 原因調査：StringOptionのゲーム側処理を停止
            option.enabled = false;

            option.transform.SetParent(scroller.Inner);

            option.gameObject.name = "WisTestOption";
            option.gameObject.SetActive(true);

            // 表示内容
            option.TitleText.text =
            Translator.GetString("WISTestOption");
            option.ValueText.text = "0";

            // 初期値
            option.Value = 0;
            option.oldValue = 0;

            // 位置
            option.transform.localPosition = new Vector3(0f, 0f, 0f);

            Debug.Log("[WIS] Test option created");
        }
    }
}