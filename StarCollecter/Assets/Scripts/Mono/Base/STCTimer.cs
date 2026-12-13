using System;
using UnityEngine;

namespace Mono
{
    /// <summary>
    /// STCObjectの時間制御
    /// </summary>
    public static class STCTimer
    {
        /// <summary>
        /// 経過時間
        /// </summary>
        public static float DeltaTime => Time.deltaTime * TimeScale;

        /// <summary>
        /// 経過物理時間
        /// </summary>
        public static float FixedDeltaTime => Time.fixedDeltaTime * TimeScale;

        /// <summary>
        /// 速度係数（時間）
        /// </summary>
        public static float TimeScale
        {
            get { return timeScale * pauseScale; }
            set { timeScale = Math.Max(0F, value); }
        }

        private static float timeScale = 1F;

        private static float pauseScale = 1F;

        /// <summary>
        /// ゲームをポーズする
        /// </summary>
        /// <param name="pauseState"></param>
        public static void Pause(bool pauseState)
        {
            pauseScale = pauseState ? 1F : 0F;
        }
    }
}
