using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Registry
{
    /// <summary>
    /// タイルレジストリ
    /// </summary>
    public static class TileRegistry
    {
        private static readonly Dictionary<string, Tile> tiles = new();

        public static bool Has(string path)
        {
            return !string.IsNullOrEmpty(path) && tiles.ContainsKey(path);
        }

        /// <summary>
        /// タイルを取得する
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public static Tile Get(string path)
        {
            Tile tile = null;

            if (!string.IsNullOrEmpty(path) && tiles.ContainsKey(path))
            {
                tile = tiles[path];
            }

            return tile;
        }

        /// <summary>
        /// タイルを登録する
        /// </summary>
        /// <param name="path"></param>
        /// <param name="tile"></param>
        public static void Set(string path, Tile tile)
        {
            if (!string.IsNullOrEmpty(path))
            {
                if (tile != null)
                {
                    tiles[path] = tile;
                }
                else
                {
                    tiles.Remove(path);
                }
            }
        }

        /// <summary>
        /// スプライトからタイルを作成して登録する
        /// </summary>
        /// <param name="path"></param>
        /// <param name="sprite"></param>
        public static void Set(string path, Sprite sprite)
        {
            if (sprite != null)
            {
                Tile tile = ScriptableObject.CreateInstance<Tile>();

                tile.sprite = sprite;

                Set(path, tile);
            }
        }

        /// <summary>
        /// アセットからロードしたスプライトからタイルを作成して登録する
        /// </summary>
        /// <param name="path"></param>
        /// <param name="spritePath"></param>
        public static bool Load(string path, string spritePath)
        {
            if (SpriteRegistry.Load(spritePath))
            {
                Set(path, SpriteRegistry.Get(spritePath));

                return true;
            }

            return false;
        }
    }
}