using System;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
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
        /// 無敵レベル
        /// </summary>
        public float InvincibilityLevel => data.InvincibilityState ? 1F : (invincibilityStep > 0F ? invincibilityStep / data.InvincibilityFrame : 0F);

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
        /// 衝突状態（水平方向）
        /// </summary>
        public bool HorizontalCollidingState => CollidingState && collidingNormal != null && Vector2.Angle(-collidingNormal, new(1F, 0F)) <= 15F;

        private float attackCooldown;

        private float invincibilityStep;

        private bool stoppingState;
        private float stoppingFrame;
        private Vector2 previousPos;

        private int collidingState;
        private Vector2 collidingNormal;

        private Vector2 reactionVelocity;

        public void Awake()
        {
            // 位置初期化
            previousPos = transform.position;
        }

        public void Update()
        {
            // クールダウン（攻撃）更新
            if (attackCooldown > 0F)
                attackCooldown -= Time.deltaTime;

            // 無敵時間更新
            if (invincibilityStep > 0F)
                invincibilityStep -= Time.deltaTime;

            // 衝突時間更新
            if (stoppingState)
            {
                stoppingFrame += Time.deltaTime;
            }
            else
            {
                stoppingFrame = 0;
            }
        }

        public void FixedUpdate()
        {
            // 静止判定
            stoppingState = Vector3.Distance(previousPos, transform.position) <= data.StoppingDistance;
            previousPos = transform.position;

            STCUtil.Invoke<Rigidbody2D>(gameObject, rb =>
            {
                // 移動と摩擦
                float friction = Mathf.Pow(data.Friction, Time.timeScale);

                rb.MovePosition(rb.position + (data.EffectiveVelocity + reactionVelocity) * Time.fixedDeltaTime);
                data.Velocity *= friction;
                reactionVelocity *= friction;
            });

            // クールダウン（攻撃）更新
            if (attackCooldown > 0F)
                attackCooldown -= Time.fixedDeltaTime;

            // 無敵時間更新
            if (invincibilityStep > 0F)
                invincibilityStep -= Time.fixedDeltaTime;

            // 衝突時間更新
            if (stoppingState)
            {
                stoppingFrame += Time.fixedDeltaTime;
            }
            else
            {
                stoppingFrame = 0;
            }
        }

        public void OnCollisionEnter2D(Collision2D collision)
        {
            collidingState++;
            collidingNormal = collision.contacts[0].normal;
            reactionVelocity = STCUtil.Abs(data.EffectiveVelocity) * collidingNormal * data.Restitution;
        }

        public void OnCollisionStay2D(Collision2D collision)
        {
            // タイルに埋まるのを阻止
            if (stoppingState && data.Velocity.sqrMagnitude > 0F)
                transform.position += (Vector3)(collision.contacts[0].normal * 0.03125F);
        }

        public void OnCollisionExit2D(Collision2D collision)
        {
            collidingState--;
        }

        /// <summary>
        /// 速度を設定する
        /// </summary>
        /// <param name="velocity"></param>
        public void SetVelocity(Vector2 velocity)
        {
            data.Velocity = velocity;
        }

        /// <summary>
        /// 速度を加算する
        /// </summary>
        /// <param name="velocity"></param>
        public void AddVelocity(Vector2 velocity)
        {
            SetVelocity(data.Velocity + velocity);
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
            return !data.InvincibilityState && invincibilityStep <= 0;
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
            invincibilityStep = data.InvincibilityFrame;
        }

        /// <summary>
        /// GameObjectがSTCObjectをアタッチしていればダメージを与える
        /// </summary>
        /// <param name="gamaObject"></param>
        public void Attack(GameObject gamaObject)
        {
            if (CanAttack())
            {
                STCUtil.Invoke<STCObject>(gamaObject, obj =>
                {
                    obj.Damage(data.EffectiveAttack);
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
