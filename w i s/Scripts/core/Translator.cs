
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;

namespace w_i_s
{
    public static class Translator
    {
        private static readonly Dictionary<string, string[]> translations
            = new Dictionary<string, string[]>();

        private static bool loaded = false;

        private static void Load()
        {
            if (loaded) return;
            loaded = true;

            try
            {
                using (Stream stream =
                    Assembly.GetExecutingAssembly()
                    .GetManifestResourceStream("w_i_s.Resources.String.csv"))
                {
                    if (stream == null)
                    {
                        UnityEngine.Debug.LogError(
                            "[WIS] String.csv not found!");
                        return;
                    }

                    using (StreamReader reader = new StreamReader(stream))
                    {
                        // 先頭行はヘッダー
                        reader.ReadLine();

                        string line;

                        while ((line = reader.ReadLine()) != null)
                        {
                            string[] values = line.Split(',');

                            if (values.Length < 3)
                                continue;

                            translations[values[0]] =
                                new string[] { values[1], values[2] };
                        }
                    }
                }

                UnityEngine.Debug.Log(
                    $"[WIS] Translation loaded: {translations.Count}");
            }
            catch (Exception ex)
            {
                UnityEngine.Debug.LogError(
                    $"[WIS] Translation error: {ex}");
            }
        }

        public static string GetString(string key)
        {
            var assembly = Assembly.GetExecutingAssembly();

            foreach (string name in assembly.GetManifestResourceNames())
            {
                UnityEngine.Debug.Log("[WIS] Resource: " + name);
            }
            Load();

            if (!translations.TryGetValue(key, out string[] values))
                return key;

            // 日本語の言語IDは11
            bool japanese = false;

            if (TranslationController.InstanceExists)
            {
                japanese =
                    TranslationController.Instance.currentLanguage
                    .languageID.ToString() == "11";
            }

            return japanese ? values[1] : values[0];
        }
    }
}
