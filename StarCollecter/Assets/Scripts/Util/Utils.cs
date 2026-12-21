using System;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Util
{
    /// <summary>
    /// ユーティリティ
    /// </summary>
    public static class Utils
    {
        public static readonly Color32 White = new(255, 255, 255, 255);
        public static readonly Color32 Magenta = new(255, 0, 192, 255);
        public static readonly Color32 Yellow = new(255, 192, 0, 255);
        public static readonly Color32 Cyan = new(0, 192, 255, 255);
        public static readonly Color32 Black = new(0, 0, 0, 255);

        /// <summary>
        /// <para>GameObjectにアタッチされたComponentを取得してActionを実行する</para>
        /// <para>GameObjectにComponentが存在しActionを実行できた場合はtrueを返す</para>
        /// <para>そうでなければfalseを返す</para>
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="gameObject"></param>
        /// <param name="action"></param>
        /// <returns></returns>
        public static bool Invoke<T>(GameObject gameObject, Action<T> action) where T : Component
        {
            if (action != null && gameObject != null && gameObject.TryGetComponent<T>(out var component))
            {
                action.Invoke(component);

                return true;
            }

            return false;
        }

        /// <summary>
        /// スプライトからタイルを作成する
        /// </summary>
        /// <param name="sprite"></param>
        /// <returns></returns>
        public static Tile CreateTile(Sprite sprite)
        {
            Tile tile = ScriptableObject.CreateInstance<Tile>();
            
            if (sprite != null)
            {
                tile.sprite = sprite;
            }

            return tile;
        }

        /// <summary>
        /// スプライトからタイルを作成する
        /// </summary>
        /// <param name="width"></param>
        /// <param name="height"></param>
        /// <param name="fragments"></param>
        /// <returns></returns>
        public static Tile CreateTile(int width, int height, params Fragment[] fragments)
        {
            return CreateTile(CreateSprite(width, height, fragments));
        }

        /// <summary>
        /// スプライトを作成する
        /// </summary>
        /// <param name="width"></param>
        /// <param name="height"></param>
        /// <param name="fragments"></param>
        /// <returns></returns>
        public static Sprite CreateSprite(int width, int height, params Fragment[] fragments)
        {
            return EditSprite(
                Sprite.Create(
                    new(width, height),
                    new(0, 0, width, height),
                    new(0.5F, 0.5F),
                    16),
                fragments);
        }

        /// <summary>
        /// スプライトを編集する
        /// </summary>
        /// <param name="sprite"></param>
        /// <param name="fragments"></param>
        /// <returns></returns>
        public static Sprite EditSprite(Sprite sprite, params Fragment[] fragments)
        {
            return EditSprite(sprite, default, fragments);
        }

        /// <summary>
        /// スプライトを編集する
        /// </summary>
        /// <param name="sprite"></param>
        /// <param name="range"></param>
        /// <param name="fragments"></param>
        /// <returns></returns>
        public static Sprite EditSprite(Sprite sprite, RectInt range, params Fragment[] fragments)
        {
            if (sprite != null)
            {
                EditTexture(sprite.texture, range, fragments);
            }

            return sprite;
        }

        /// <summary>
        /// テクスチャを編集する
        /// </summary>
        /// <param name="texture"></param>
        /// <param name="fragments"></param>
        /// <returns></returns>
        public static Texture2D EditTexture(Texture2D texture, params Fragment[] fragments)
        {
            return EditTexture(texture, default, fragments);
        }

        /// <summary>
        /// テクスチャを編集する
        /// </summary>
        /// <param name="texture"></param>
        /// <param name="range"></param>
        /// <param name="fragments"></param>
        /// <returns></returns>
        public static Texture2D EditTexture(Texture2D texture, RectInt range, params Fragment[] fragments)
        {
            if (texture != null && texture.isReadable)
            {
                int width = texture.width;
                int height = texture.height;

                Color32[] pixels = new Color32[width * height];
                int i0, i1, j0, j1;

                if (range != default)
                {
                    i0 = Math.Clamp(range.xMin, 0, width - 1);
                    i1 = Math.Clamp(range.xMax, 0, width - 1);
                    j0 = Math.Clamp(range.yMin, 0, height - 1);
                    j1 = Math.Clamp(range.yMax, 0, height - 1);
                }
                else
                {
                    i0 = 0;
                    i1 = width - 1;
                    j0 = 0;
                    j1 = height - 1;
                }

                foreach (Fragment fragment in fragments)
                {
                    if (fragment == null)
                        continue;

                    for (int j = j0; j <= j1; ++j)
                    {
                        for (int i = i0; i <= i1; ++i)
                        {
                            pixels[i + j * width] = fragment.Invoke(texture, i, j, width, height);
                        }
                    }
                }

                texture.SetPixels32(pixels);
                texture.Apply();
            }

            return texture;
        }

        /// <summary>
        /// ピクセル毎に実行され新しいピクセルを返す
        /// </summary>
        /// <param name="texture2D"></param>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <returns></returns>
        public delegate Color32 Fragment(Texture2D texture2D, int x, int y, int width, int height);
    }
}
