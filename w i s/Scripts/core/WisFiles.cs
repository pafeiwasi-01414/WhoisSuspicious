using System.IO;
using System.Reflection;
using BepInEx;

namespace wis.Core
{
    public static class WisFiles
    {
        public static void CreateFiles()
        {
            string presetsFolder = Path.Combine(
                Paths.GameRootPath,
                "Presets"
            );

            if (!Directory.Exists(presetsFolder))
            {
                Directory.CreateDirectory(presetsFolder);

                UnityEngine.Debug.Log(
                    $"[WIS] Presetsフォルダを作成しました: {presetsFolder}"
                );
            }
        }
    }
}