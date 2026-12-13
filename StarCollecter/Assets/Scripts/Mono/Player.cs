using System;
using UnityEngine;
using UnityEngine.InputSystem;
using Util;

namespace Mono
{
    /// <summary>
    /// プレイヤー
    /// </summary>
    public class Player : STCObject
    {
        [Header("操作不能")]
        [SerializeField] private bool lockState;

        [Header("移動速度（X軸）")]
        [SerializeField] private float horizontalSpeed = 3;

        [Header("移動速度（Y軸）")]
        [SerializeField] private float verticalSpeed = 5;

        [Header("集めたスター数")]
        [SerializeField] private int stars;

        [Header("獲得スコア")]
        [SerializeField] private long scores;

        /// <summary>
        /// 操作不能
        /// </summary>
        public bool LockState
        {
            get { return lockState; }
            set { lockState = value; }
        }

        /// <summary>
        /// 移動速度（X軸）
        /// </summary>
        public float HorizontalSpeed
        {
            get { return horizontalSpeed; }
            set { horizontalSpeed = value; }
        }

        /// <summary>
        /// 移動速度（Y軸）
        /// </summary>
        public float VerticalSpeed
        {
            get { return verticalSpeed; }
            set { verticalSpeed = value; }
        }

        /// <summary>
        /// 集めたスター数
        /// </summary>
        public int Stars
        {
            get { return stars; }
            set { stars = value; }
        }

        /// <summary>
        /// 獲得スコア
        /// </summary>
        public long Scores
        {
            get { return scores; }
            set { scores = value; }
        }

        /// <summary>
        /// 移動状態
        /// </summary>
        private float motionState;

        /// <summary>
        /// 移動方向
        /// </summary>
        private Vector2 movement;

        /// <summary>
        /// 移動入力
        /// </summary>
        private InputAction moveAction;

        public new void Awake()
        {
            // インスタンス登録
            STCInstance.Player = this;

            // 入力初期化
            STCUtil.Invoke<PlayerInput>(gameObject, input => moveAction = input.actions.FindActionMap("Player").FindAction("Move"));

            base.Awake();
        }

        public new void FixedUpdate()
        {
            // 入力取得
            if (moveAction != null)
            {
                movement = moveAction.ReadValue<Vector2>();

                if (movement.sqrMagnitude > 0F)
                {
                    motionState = 1F;
                }
            }

            // 横移動
            data.Velocity = new(HorizontalSpeed, data.Velocity.y);

            // 縦移動
            if (!LockState && motionState > 0)
            {
                Vector2 velocity = movement * new Vector2(0, VerticalSpeed);

                if (!CollidingState || Math.Abs(STCUtil.Angle(velocity, CollidingDirection)) > 45)
                {
                    data.Velocity += velocity;
                }

                motionState -= STCTimer.FixedDeltaTime;
            }

            base.FixedUpdate();
        }
    }
}