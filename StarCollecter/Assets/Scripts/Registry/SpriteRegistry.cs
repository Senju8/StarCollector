using System.Collections.Generic;
using UnityEngine;

namespace Registry
{
    /// <summary>
    /// スプライトレジストリ
    /// </summary>
    public static class SpriteRegistry
    {
        public const string TEXTURE_LOCATION = "Textures";

        private static readonly Dictionary<string, Sprite> sprites = new();

        /// <summary>
        /// スプライトを取得する
        /// </summary>
        /// <param name="path"></param>
        public static Sprite Get(string path)
        {
            Sprite sprite = null;

            if (!string.IsNullOrEmpty(path) && sprites.ContainsKey(path))
            {
                sprite = sprites[path];
            }

            return sprite;
        }

        /// <summary>
        /// スプライトを登録する
        /// </summary>
        /// <param name="path"></param>
        /// <param name="prefab"></param>
        public static void Set(string path, Sprite sprite)
        {
            if (!string.IsNullOrEmpty(path))
            {
                if (sprite != null)
                {
                    sprites[path] = sprite;
                }
                else
                {
                    sprites.Remove(path);
                }
            }
        }

        /// <summary>
        /// スプライトをアセットからロードして登録する
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public static bool Load(string path)
        {
            Texture texture = Resources.Load<Texture>($"{TEXTURE_LOCATION}/{path}");

            if (texture is Texture2D texture2D)
            {
                Set(path, Sprite.Create(
                    texture2D,
                    new(0, 0, texture2D.width, texture2D.height),
                    new(0.5F, 0.5F),
                    16F));

                return true;
            }

            return false;
        }

        public delegate Color32 Editor(Texture2D texture2D, int x, int y);
    }
}
