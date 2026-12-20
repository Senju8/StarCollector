using System;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Stage
{
    /// <summary>
    /// タイルの配置条件
    /// </summary>
    [Serializable]
    public class TileCondition
    {
        public const int SIZE = 3;

        [Header("必要な隣接タイル")]
        [SerializeField] private Vector2Int[] requires = new Vector2Int[0];

        private bool[,] table;
        private int hashCode = -1;

        public override int GetHashCode()
        {
            CreateTable();

            return hashCode;
        }

        public override bool Equals(object obj)
        {
            if (obj == this)
            {
                return true;
            }

            return obj is TileCondition condition && condition.GetHashCode() == GetHashCode();
        }

        /// <summary>
        /// 指定位置に隣接タイルが必要であるか
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <returns></returns>
        public bool Requires(int x, int y)
        {
            if (x == 0 && y == 0)
                return true;

            CreateTable();

            int c = SIZE >> 1;
            int i = x + c;
            int j = y + c;

            return i >= 0 && i < SIZE && j >= 0 && j < SIZE && table[i, j];
        }

        /// <summary>
        /// タイルマップの状態が条件に合致するかどうか
        /// </summary>
        /// <param name="tilemap"></param>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <returns></returns>
        public bool Match(Tilemap tilemap, int x, int y)
        {
            if (tilemap != null)
            {
                int c = SIZE >> 1;
                int hashCode = 0;

                for (int j = 0; j < SIZE; ++j)
                {
                    for (int i = 0; i < SIZE; ++i)
                    {
                        hashCode = (tilemap.HasTile(new(x + i - c, y + j - c)) ? 1 : 0) << (i + j * SIZE);
                    }
                }

                return hashCode == GetHashCode();
            }

            return false;
        }

        /// <summary>
        /// 最適化のためにテーブルとハッシュコードを生成する
        /// </summary>
        private void CreateTable()
        {
            if (table == null)
            {
                table = new bool[SIZE, SIZE];
                hashCode = -1;

                if (requires != null)
                {
                    int maxCount = SIZE * SIZE - 1;
                    int count = 0;

                    int i, j, c = SIZE >> 1;

                    hashCode = 0;

                    // テーブル生成
                    foreach (Vector2Int vec2i in requires)
                    {
                        i = vec2i.x + c;
                        j = vec2i.y + c;

                        if (
                            !(i == c && j == c) &&
                            i >= 0 && i < SIZE &&
                            j >= 0 && j < SIZE &&
                            !table[i, j])
                        {
                            table[i, j] = true;
                            count++;
                        }

                        if (count >= maxCount)
                            break;
                    }

                    // ハッシュコード生成
                    for (int y = 0; y < SIZE; ++y)
                    {
                        for (int x = 0; x < SIZE; ++x)
                        {
                            hashCode = (table[x, y] ? 1 : 0) << (x + y * SIZE);
                        }
                    }
                }
            }
        }
    }
}
