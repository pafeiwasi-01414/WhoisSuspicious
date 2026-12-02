using System.IO;
using UnityEngine;
using BepInEx;

namespace wis.Core
{
    public static class ImageLoader
    {
        public static Sprite LoadSprite(string fileName)
        {
            string path = Path.Combine(
                Paths.BepInExRootPath,
                "Images",
                fileName);

            Debug.Log($"[WIS] Loading image: {path}");

            if (!File.Exists(path))
            {
                Debug.LogError($"[WIS] Image not found: {path}");
                return null;
            }

            byte[] bytes = File.ReadAllBytes(path);

            Texture2D tex = new Texture2D(2, 2);

            bool ok = tex.LoadImage(bytes);

            if (!ok)
            {
                Debug.LogError($"[WIS] Failed to decode image: {fileName}");
                return null;
            }

            Debug.Log($"[WIS] Image loaded successfully: {fileName}");

            return Sprite.Create(
                tex,
                new Rect(0, 0, tex.width, tex.height),
                new Vector2(0.5f, 0.5f),
                100f);
        }
    }
}