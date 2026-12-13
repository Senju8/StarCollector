using System;
using UnityEngine;
using Util;

namespace Mono
{
    /// <summary>
    /// <para>プレイヤー、アイテム、スター、敵などが継承する</para>
    /// <para>STCDataにHPや速度を保持する</para>
    /// </summary>
    public class STCObject : MonoBehaviour
    {
        [Header("データ")]
        [SerializeField] protected STCData data = new();

        /// <summary>
        /// データ
        /// </summary>
        public STCData Data
        {
            get { return data; }
            set { data = value ?? new(); }
        }

        /// <summary>
        /// 静止状態
        /// </summary>
        public bool StoppingState => stoppingState;

        /// <summary>
        /// 静止時間
        /// </summary>
        public float StoppingFrame => stoppingFrame;

        /// <summary>
        /// 衝突状態
        /// </summary>
        public bool CollidingState => collidingState > 0;

        /// <summary>
        /// 衝突方向
        /// </summary>
        public Vector2 CollidingDirection => collidingDirection;

        private float attackCooldown;

        private float invincibilityFrame;

        private bool stoppingState;
        private float stoppingFrame;
        private Vector2 previousPos;

        private int collidingState;
        private Vector2 collidingDirection;

        public void Awake()
        {
            // 位置初期化
            previousPos = transform.position;
        }

        public void Update()
        {
            // クールダウン（攻撃）更新
            attackCooldown -= STCTimer.DeltaTime;

            // 無敵時間更新
            invincibilityFrame -= STCTimer.DeltaTime;

            // 衝突時間更新
            if (stoppingState)
            {
                stoppingFrame += STCTimer.DeltaTime;
            }
            else
            {
                stoppingFrame = 0;
            }
        }

        public void FixedUpdate()
        {
            // 静止判定
            stoppingState = STCUtil.Distance(previousPos, transform.position) <= data.StoppingDistance;
            previousPos = transform.position;

            STCUtil.Invoke<Rigidbody2D>(gameObject, rb =>
            {
                // 移動と摩擦
                rb.linearVelocity = data.EffectiveVelocity * STCTimer.TimeScale;
                data.Velocity *= Mathf.Pow(data.Friction, STCTimer.TimeScale);
            });
        }

        public void OnCollisionEnter2D(Collision2D collision)
        {
            collidingState++;
            collidingDirection = collision.contacts[0].normal * -1;
        }

        public void OnCollisionExit2D(Collision2D collision)
        {
            collidingState--;
        }

        /// <summary>
        /// 体力を回復する
        /// </summary>
        /// <param name="amount"></param>
        public void Heal(float amount)
        {
            data.HP += amount;
        }

        /// <summary>
        /// ダメージを与えられるかどうか
        /// </summary>
        /// <returns></returns>
        public bool CanDamage()
        {
            return !data.InvincibilityState && invincibilityFrame <= 0;
        }

        /// <summary>
        /// ダメージを与える
        /// </summary>
        /// <param name="amount"></param>
        public void Damage(float amount)
        {
            if (CanDamage())
            {
                data.HP -= amount;
                StartInvincibilityFrame();
            }
        }

        /// <summary>
        /// 攻撃できるかどうか
        /// </summary>
        /// <returns></returns>
        public bool CanAttack()
        {
            return attackCooldown <= 0;
        }

        /// <summary>
        /// 無敵時間を開始する
        /// </summary>
        public void StartInvincibilityFrame()
        {
            invincibilityFrame = data.InvincibilityFrame;
        }

        /// <summary>
        /// GameObjectがSTCObjectをアタッチしていればダメージを与える
        /// </summary>
        /// <param name="gamaObject"></param>
        public void Attack(GameObject gamaObject)
        {
            if (CanAttack())
            {
                STCUtil.Invoke<STCObject>(gamaObject, stcobj =>
                {
                    stcobj.Damage(data.EffectiveAttack);
                    StartAttackCooldown();
                });
            }
        }

        /// <summary>
        /// クールダウン（攻撃）を開始する
        /// </summary>
        public void StartAttackCooldown()
        {
            attackCooldown = data.AttackCooldown;
        }
    }
}
