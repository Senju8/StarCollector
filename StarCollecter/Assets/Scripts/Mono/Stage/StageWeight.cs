using System;
using UnityEngine;

namespace Mono
{
    /// <summary>
    /// ステージIDと重さを保持する
    /// </summary>
    [Serializable]
    public class StageWeight
    {
        [Header("ID")]
        [SerializeField] private string id;

        [Header("重さ")]
        [SerializeField] private int weight;

        /// <summary>
        /// ID
        /// </summary>
        public string ID => id;

        /// <summary>
        /// 重さ
        /// </summary>
        public int Weight => weight;
    }
}
