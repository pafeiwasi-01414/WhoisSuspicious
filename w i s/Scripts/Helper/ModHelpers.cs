using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEngine;
// へるぷみーもっど
namespace wis
{
    public static class ModHelpers
    {
        public static Dictionary<string, Sprite> CachedSprites = new();
        public static Dictionary<string, Texture2D> CachedTexture = new();

        public static Texture2D LoadTextureFromResources(string path)
        {
            try
            {
                if (CachedTexture.TryGetValue(path, out Texture2D texture))
                    return texture;

                texture = new Texture2D(
                    2,
                    2,
                    TextureFormat.ARGB32,
                    true
                );

                Assembly assembly =
                    Assembly.GetExecutingAssembly();

                Stream stream =
                    assembly.GetManifestResourceStream(path);

                if (stream == null)
                {
                    Debug.LogError(
                        "[WIS] Resource not found: " + path
                    );
                    return null;
                }

                var byteTexture = new byte[stream.Length];

                stream.Read(
                    byteTexture,
                    0,
                    (int)stream.Length
                );

                ImageConversion.LoadImage(
                    texture,
                    byteTexture,
                    false
                );

                texture.hideFlags |=
                    HideFlags.HideAndDontSave |
                    HideFlags.DontSaveInEditor;

                return CachedTexture[path] = texture;
            }
            catch (Exception ex)
            {
                Debug.LogError(
                    "[WIS] Error loading texture: " +
                    path +
                    "\n" +
                    ex
                );

                return null;
            }
        }

        public static Sprite LoadSpriteFromResources(
            string path,
            float pixelsPerUnit)
        {
            try
            {
                string key = path + pixelsPerUnit;

                if (CachedSprites.TryGetValue(
                    key,
                    out var sprite))
                {
                    return sprite;
                }

                Texture2D texture =
                    LoadTextureFromResources(path);

                if (texture == null)
                    return null;

                sprite = Sprite.Create(
                    texture,
                    new Rect(
                        0,
                        0,
                        texture.width,
                        texture.height
                    ),
                    new Vector2(0.5f, 0.5f),
                    pixelsPerUnit
                );

                sprite.hideFlags |=
                    HideFlags.HideAndDontSave |
                    HideFlags.DontSaveInEditor;

                return CachedSprites[key] = sprite;
            }
            catch (Exception ex)
            {
                Debug.LogError(
                    "[WIS] Error loading sprite: " +
                    path +
                    "\n" +
                    ex
                );

                return null;
            }
        }
    }
}