using HarmonyLib;
// よくある一人でも開始できるヤツ
[HarmonyPatch(typeof(GameStartManager), nameof(GameStartManager.Start))]
public static class StartPatch
{
    public static void Postfix(GameStartManager __instance)
    {
        __instance.MinPlayers = 1;
    }
}