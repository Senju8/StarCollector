using System;
using System.Collections.Generic;
using UnityEngine;
using Util;

namespace Registry
{
    /// <summary>
    /// スプライトレジストリ
    /// </summary>
    public static class SpriteRegistry
    {
        public const string SPRITE_LOCATION = "Sprites";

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
        /// <param name="sprite"></param>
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
        /// <param name="state"></param>
        /// <returns></returns>
        public static bool Load(string path)
        {
            if (!string.IsNullOrEmpty(path) && Resources.Load<Texture>($"{SPRITE_LOCATION}/{path}") is Texture2D texture)
            {
                Set(path, Sprite.Create(
                    texture,
                    new(0, 0, texture.width, texture.height),
                    new(0.5F, 0.5F),
                    16F));

                return true;
            }

            return false;
        }
    }
}
