using BepInEx.Configuration;
using System.Linq;
using UnityEngine;
// タイトルの色を変える謎設定
namespace wis.Core
{
    public static class ColorManager
    {
        public static string GetColoredText(string text, string color)
        {
            if (string.IsNullOrWhiteSpace(color))
                color = "00BFFF";

            switch (color.ToLower())
            {
                case "rainbow":
                    return Rainbow(text);

                case "random":
                    return $"<color=#{RandomColor()}>{text}</color>";

                default:
                    // カラーコードとして扱う
                    return $"<color=#{color}>{text}</color>";
            }
        }

        private static string Rainbow(string text)
        {
            string[] colors =
            {
                "FF0000", // 赤
                "FF7F00", // オレンジ
                "FFFF00", // 黄
                "00FF00", // 緑
                "00BFFF", // 水色
                "0000FF", // 青
                "8B00FF"  // 紫
            };

            string result = "";

            for (int i = 0; i < text.Length; i++)
            {
                result += $"<color=#{colors[i % colors.Length]}>{text[i]}</color>";
            }

            return result;
        }

        private static string RandomColor()
        {
            Color color = new Color(
                Random.value,
                Random.value,
                Random.value);

            return ColorUtility.ToHtmlStringRGB(color);
        }
        public static ConfigEntry<string> PluginColor;
    }
}