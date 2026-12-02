using HarmonyLib;
// 1.0.3.2で追加した公開ルームができなくするやつ
namespace wis.Patches
{
    [HarmonyPatch(typeof(GameStartManager), nameof(GameStartManager.MakePublic))]
    public static class BlockPublicLobbyPatch
    {
        public static bool Prefix()
        {
            if (DestroyableSingleton<NotificationPopper>.Instance != null)
            {
                DestroyableSingleton<NotificationPopper>.Instance
                    .AddDisconnectMessage("Among usの都合上、公開ルームにはできません。");
            }

            return false;
        }
    }
}