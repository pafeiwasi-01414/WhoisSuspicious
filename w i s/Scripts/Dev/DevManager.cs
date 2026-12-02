using HarmonyLib;

public static class DevManager
{
    public static void Load()
    {
        Harmony harmony = WisPlugin.Harmony;

        harmony.PatchAll(typeof(DevMenu.cs));
        harmony.PatchAll(typeof(TestCommandPatch));
        harmony.PatchAll(typeof(DevRolePatch));

        // 開発中役職登録
        CustomRoleManager.RegisterRole<TestRole>();

        Logger.LogInfo("Dev features loaded");
    }
}