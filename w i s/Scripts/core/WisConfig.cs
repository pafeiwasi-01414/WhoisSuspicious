using BepInEx.Configuration;
// なんか...だね...
namespace wis
{
    public static class WisConfig
    {
        public static ConfigEntry<string> PluginName;
        public static ConfigEntry<string> PluginColor;

        public static void Load(ConfigFile config)
        {
            PluginName = config.Bind(
                "Appearance",
                "PluginName",
                "Who Is Suspicious",
                "表示するMOD名");

            PluginColor = config.Bind(
                "Appearance",
                "PluginColor",
                "00BFFF",
                "MOD名の色（16進数カラーコード、Rainbow、Random）");
        }
    }
}