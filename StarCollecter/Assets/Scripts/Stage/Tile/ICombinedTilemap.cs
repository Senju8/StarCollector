using UnityEngine;
using UnityEngine.Tilemaps;

namespace Stage
{
    /// <summary>
    /// 複数のタイルマップを一元的に扱えるようにする
    /// </summary>
    public interface ICombinedTilemap
    {
        /// <summary>
        /// タイルが存在するか
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <returns></returns>
        bool HasTile(float x, float y);

        /// <summary>
        /// タイルを取得する
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <returns></returns>
        Tile GetTile(float x, float y);

        /// <summary>
        /// タイルを設定する
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        void SetTile(float x, float y, Tile tile);
    }
}