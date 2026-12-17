using System;
using UnityEngine;

namespace Stage
{
    /// <summary>
    /// タイル
    /// </summary>
    [Serializable]
    public class StageTile
    {
        [Header("ID")]
        [SerializeField] private string id;

        [Header("スプライトデータ")]
        [SerializeField] private SpriteData[] sprites;

        /// <summary>
        /// スプライトデータ
        /// </summary>
        [Serializable]
        public class SpriteData
        {
            [Header("スプライト")]
            [SerializeField] private Sprite sprite;

            [Header("優先順位")]
            [SerializeField] private int priority;

            /// <summary>
            /// スプライト
            /// </summary>
            public Sprite Sprite => sprite;

            /// <summary>
            /// 優先順位
            /// </summary>
            public int Priority => priority;
        }
    }
}