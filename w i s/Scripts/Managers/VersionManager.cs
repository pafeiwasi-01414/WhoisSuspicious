using UnityEngine;
// バージョンの管理
namespace wis
{
    public enum WisVersion
    {
        Release,
        Snapshot
    }

    public static class VersionManager
    {
        public static WisVersion CurrentVersion;

        public static void Load()
        {
            CurrentVersion =
                (WisVersion)PlayerPrefs.GetInt("wisVersion", 0);
        }

        public static void Save(WisVersion version)
        {
            CurrentVersion = version;

            PlayerPrefs.SetInt("wisVersion", (int)version);
            PlayerPrefs.Save();
        }
    }
}