using System.Collections.Generic;

namespace wis
{
    public static class WisPresetManager
    {
        private static List<WisPreset> presets = new();
        private static int currentIndex = 0;

        public static IReadOnlyList<WisPreset> Presets => presets;

        public static WisPreset CurrentPreset
        {
            get
            {
                if (presets.Count == 0)
                    return null;

                return presets[currentIndex];
            }
        }

        public static int CurrentIndex => currentIndex;

        public static void Load()
        {
            presets = WisPresetLoader.LoadPresets();
            currentIndex = 0;
        }

        public static void Next()
        {
            if (presets.Count == 0)
                return;

            currentIndex++;

            if (currentIndex >= presets.Count)
                currentIndex = 0;
        }

        public static void Previous()
        {
            if (presets.Count == 0)
                return;

            currentIndex--;

            if (currentIndex < 0)
                currentIndex = presets.Count - 1;
        }
    }
}