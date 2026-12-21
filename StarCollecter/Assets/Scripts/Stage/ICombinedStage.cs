using UnityEngine.Tilemaps;

namespace Stage
{
    /// <summary>
    /// 複数のステージを一元的に管理できるようにする
    /// </summary>
    public interface ICombinedStage
    {
        /// <summary>
        /// タイルが存在するかどうか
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
        /// <param name="tile"></param>
        void SetTile(float x, float y, Tile tile);
    }
}
