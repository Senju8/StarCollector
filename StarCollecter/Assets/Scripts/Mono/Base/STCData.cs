using System;
using UnityEngine;

namespace Mono
{
    /// <summary>
    /// <para>HPや速度などを保持する</para>
    /// </summary>
    [Serializable]
    public class STCData
    {
        [Header("タイプ名")]
        [SerializeField] private string type = "Unknown";
        
        [Header("HP")]
        [SerializeField] private float hp = 2F;

        [Header("MP")]
        [SerializeField] private float mp;

        [Header("攻撃力")]
        [SerializeField] private float attack = 1F;

        [Header("クールダウン（攻撃）")]
        [SerializeField] private float attackCooldown = 1F;

        [Header("無敵時間")]
        [SerializeField] private float invincibilityFrame = 1F;

        [Header("無敵状態")]
        [SerializeField] private bool invincibilityState;

        [Header("速度係数")]
        [SerializeField] private Vector2 velocityScale = new(1F, 1F);

        [Header("摩擦係数")]
        [SerializeField] private float friction;

        [Header("反発係数")]
        [SerializeField] private float restitution = 2F;

        [Header("静止距離")]
        [SerializeField] private float stoppingDistance = 0.01F;

        /// <summary>
        /// タイプ名
        /// </summary>
        public string Type => type;

        /// <summary>
        /// HP
        /// </summary>
        public float HP
        {
            get { return hp; }
            set { hp = Math.Max(0, value); }
        }

        /// <summary>
        /// MP
        /// </summary>
        public float MP
        {
            get { return mp; }
            set { mp = Math.Max(0, value); }
        }

        /// <summary>
        /// 攻撃力
        /// </summary>
        public float Attack
        {
            get { return attack; }
            set { attack = Math.Max(0, value); }
        }

        /// <summary>
        /// クールダウン（攻撃）
        /// </summary>
        public float AttackCooldown
        {
            get { return attackCooldown; }
            set { attackCooldown = Math.Max(0, value); }
        }

        /// <summary>
        /// 無敵時間
        /// </summary>
        public float InvincibilityFrame
        {
            get { return invincibilityFrame; }
            set { invincibilityFrame = Math.Max(0, value); }
        }

        /// <summary>
        /// 無敵状態
        /// </summary>
        public bool InvincibilityState
        {
            get { return invincibilityState; }
            set { invincibilityState = value; }
        }

        /// <summary>
        /// 速度
        /// </summary>
        public Vector2 Velocity
        {
            get { return velocity; }
            set { velocity = value; }
        }

        /// <summary>
        /// 速度係数
        /// </summary>
        public Vector2 VelocityScale
        {
            get { return velocityScale; }
            set { velocityScale = value; }
        }

        /// <summary>
        /// 摩擦係数
        /// </summary>
        public float Friction
        {
            get { return friction; }
            set { friction = Math.Clamp(friction, 0, 1); }
        }

        /// <summary>
        /// 反発係数
        /// </summary>
        public float Restitution
        {
            get { return restitution; }
            set { restitution = Math.Max(1, value); }
        }

        /// <summary>
        /// 静止距離
        /// </summary>
        public float StoppingDistance
        {
            get { return stoppingDistance; }
            set { stoppingDistance = Math.Max(0, value); }
        }

        /// <summary>
        /// 実効攻撃力
        /// </summary>
        public float EffectiveAttack => attack;

        /// <summary>
        /// 実効速度
        /// </summary>
        public Vector2 EffectiveVelocity => velocity * velocityScale;

        private Vector2 velocity;
    }
}
