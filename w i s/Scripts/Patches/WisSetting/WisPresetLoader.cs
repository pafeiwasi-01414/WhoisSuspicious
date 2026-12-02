using System;
using System.Collections.Generic;
using System.IO;

namespace wis
{
    public static class WisPresetLoader
    {
        private const int MaxPresets = 10;

        public static List<WisPreset> LoadPresets()
        {
            List<WisPreset> presets = new();

            string presetsFolder = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Presets"
            );

            if (!Directory.Exists(presetsFolder))
            {
                Directory.CreateDirectory(presetsFolder);
                return presets;
            }

            string[] files = Directory.GetFiles(
                presetsFolder,
                "*.txt"
            );

            Array.Sort(files);

            foreach (string file in files)
            {
                if (presets.Count >= MaxPresets)
                    break;

                string name = Path.GetFileNameWithoutExtension(file);

                presets.Add(new WisPreset
                {
                    Name = name,
                    ImpostorCount = 0,
                    CrewmateCount = 0,
                    NeutralCount = 0
                });
            }

            return presets;
        }
    }
}