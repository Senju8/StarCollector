using UnityEngine;

namespace Mono
{
    /// <summary>
    /// <para>STCのインスタンス置き場</para>
    /// <para>取得タイミングによってはnullになる可能性あり</para>
    /// </summary>
    public static class STCInstance
    {
        /// <summary>
        /// プレイヤー
        /// </summary>
        public static Player Player;

        /// <summary>
        /// メインカメラ
        /// </summary>
        public static MainCamera MainCamera;
    }
}
