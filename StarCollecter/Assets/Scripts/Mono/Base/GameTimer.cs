using System;
using UnityEngine;

namespace Mono
{
    /// <summary>
    /// STCObjectの時間制御
    /// </summary>
    public class GameTimer : MonoBehaviour
    {
        [Header("速度係数（時間）")]
        [SerializeField] private float timeScale = 1F;

        [Header("ポーズ状態")]
        [SerializeField] private bool pauseState = false;

        /// <summary>
        /// 速度係数（時間）
        /// </summary>
        public float TimeScale
        {
            get { return timeScale * (pauseState ? 0F : 1F); }
            set { timeScale = Math.Max(0F, value); }
        }

        /// <summary>
        /// ポーズ状態
        /// </summary>
        public bool PuaseState
        {
            get { return pauseState; }
            set { pauseState = value; }
        }

        /// <summary>
        /// 経過時間
        /// </summary>
        public float DeltaTime => Time.deltaTime * TimeScale;

        /// <summary>
        /// 経過物理時間
        /// </summary>
        public float FixedDeltaTime => Time.fixedDeltaTime * TimeScale;

        public void Awake()
        {
            // インスタンス登録
        }
    }
}