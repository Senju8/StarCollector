using System;
using UnityEngine;

namespace Stage
{
    /// <summary>
    /// ステージのIDと重さを保持する
    /// </summary>
    [Serializable]
    public class StageWeight
    {
        [Header("ID")]
        [SerializeField] private string id;

        [Header("重さ")]
        [SerializeField] private int weight;

        public StageWeight(string id, int weight)
        {
            this.id = id;
            this.weight = weight;
        }

        /// <summary>
        /// ID
        /// </summary>
        public string Id => id;

        /// <summary>
        /// 重さ
        /// </summary>
        public int Weight => weight;
    }
}