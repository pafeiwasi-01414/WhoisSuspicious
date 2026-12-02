using HarmonyLib;
/// デバッグ以外はfalse
namespace wis.Patches
{
    [HarmonyPatch(typeof(LogicGameFlowNormal), nameof(LogicGameFlowNormal.CheckEndCriteria))]
    public static class NoEndPatch
    {
        public static bool Prefix()
        {
            return false;
        }
    }
}