using HarmonyLib;
// なんとすごいことにゲームを探すボタンを消せちゃいます
namespace wis.Patches
{
    [HarmonyPatch(typeof(MainMenuManager), nameof(MainMenuManager.Start))]
    public static class FindGamePatch
    {
        public static void Postfix(MainMenuManager __instance)
        {
            if (__instance.findGameButton != null)
            {
                __instance.findGameButton.gameObject.SetActive(false);
            }
        }
    }
}