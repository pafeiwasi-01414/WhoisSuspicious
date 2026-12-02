using HarmonyLib;
// かぼすさんが教えてくれたmodアイコンの表示
[HarmonyPatch(typeof(ModManager), nameof(ModManager.LateUpdate))]
public static class ModStampPatch
{
    public static void Postfix()
    {
        ModManager.Instance.ShowModStamp();
    }
}