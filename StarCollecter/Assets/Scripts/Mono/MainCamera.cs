using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Mono
{
    /// <summary>
    /// メインカメラ
    /// </summary>
    public class MainCamera : MonoBehaviour
    {
        [Header("手ブレ状態")]
        [SerializeField] private bool shakeState = true;

        [Header("手ブレの速さ")]
        [SerializeField] private float shakeSpeed = 50F;

        [Header("手ブレの大きさ")]
        [SerializeField] private Vector2 shakeScale = new(0.25F, 0.125F);

        private Vector2 oldBasePos;
        private Vector2 basePos;

        private GameObject targetObject;
        private GameObject thrownObject;

        private bool moveState;
        private float moveDuration = 1F;
        private float moveElapsedTime;
        private float moveProgress = 1F;

        private bool vibState;
        private float vibSpeed = 3000F;
        private float vibScale = 0.5F;
        private float vibDuration = 1F;
        private float vibElapsedTime;
        private float vibProgress = 1F;

        void Awake()
        {
            // 初期化
            oldBasePos = basePos = transform.position;
        }

        void FixedUpdate()
        {
            // 移動
            Vector2 nextBasePos = basePos;

            if (targetObject != null)
            {
                nextBasePos = new(targetObject.transform.position.x, targetObject.transform.position.y);
            }

            basePos = Vector2.Lerp(oldBasePos, nextBasePos, moveProgress);

            // 手ブレ
            Vector2 shakePos = Vector2.zero;

            if (shakeState)
            {
                float angle = Time.time * shakeSpeed * Mathf.Deg2Rad;

                shakePos = new(Mathf.Cos(angle), Mathf.Sin(angle * 2F));
                shakePos *= shakeScale;
            }

            // 振動
            Vector2 vibPos = Vector2.zero;

            if (vibState)
            {
                float delta = 144F;

                float angle0 = Mathf.Floor(Time.time * vibSpeed / delta) * delta;
                float angle1 = angle0 + delta;
                float step = Time.time * vibSpeed % delta / delta;

                float scale = vibScale;
                float remaining = Math.Max(0F, vibDuration - vibElapsedTime);
                float decayDuration = 0.5F;

                angle0 *= Mathf.Deg2Rad;
                angle1 *= Mathf.Deg2Rad;

                if (remaining < decayDuration)
                {
                    scale *= remaining / decayDuration;
                }

                vibPos = Vector2.Lerp(
                    new(Mathf.Cos(angle0), Mathf.Sin(angle0)),
                    new(Mathf.Cos(angle1), Mathf.Sin(angle1)),
                    step);

                vibPos *= scale;
            }

            // カメラ位置更新
            Vector2 cameraPos = basePos + shakePos + vibPos;

            transform.position = new(cameraPos.x, cameraPos.y, transform.position.z);

            // 状態更新
            if (moveState)
            {
                moveElapsedTime += Time.fixedDeltaTime;
                moveProgress = moveDuration > 0F ? Mathf.Clamp(moveElapsedTime / moveDuration, 0F, 1F) : 0F;

                if (moveProgress >= 1F)
                {
                    moveState = false;
                    moveElapsedTime = moveDuration;
                }
            }

            if (vibState)
            {
                vibElapsedTime += Time.fixedDeltaTime;
                vibProgress = vibDuration > 0F ? Mathf.Clamp(vibElapsedTime / vibDuration, 0F, 1F) : 0F;

                if (vibProgress > 1F)
                {
                    vibState = false;
                    vibElapsedTime = vibDuration;
                }
            }
        }

        /// <summary>
        /// カメラターゲット（追従対象）
        /// </summary>
        public GameObject TargetObject
        {
            get { return targetObject; }
            set
            {
                targetObject = null;

                if (value != null && value != gameObject)
                {
                    targetObject = value;

                    if (thrownObject != null)
                        UnityEngine.Object.Destroy(thrownObject);

                    Debug.Log($"メインカメラの追従対象を{targetObject.name}に設定しました！");
                }

                Move();
            }
        }

        private void Move()
        {
            moveState = true;
            moveElapsedTime = 0F;
            moveProgress = 0F;
            oldBasePos = basePos;
        }

        /// <summary>
        /// カメラを投げる（追従解除）
        /// </summary>
        /// <param name="state"></param>
        public void Throw(Vector2 velocity = default)
        {
            GameObject thrownObject = new("Thrown Camera");

            if (thrownObject != null)
            {
                Rigidbody2D rb = thrownObject.AddComponent<Rigidbody2D>();

                rb.linearDamping = 0;
                rb.angularDamping = 0F;
                rb.gravityScale = 0F;
                rb.position = basePos;
                rb.linearVelocity = velocity;

                TargetObject = thrownObject;
                this.thrownObject = thrownObject;
            }
        }

        /// <summary>
        /// カメラを振動させる
        /// </summary>
        /// <param name="duration">秒数</param>
        public void Vibrate(float duration = 1)
        {
            vibState = true;
            vibDuration = Math.Max(0F, duration);
            vibElapsedTime = 0F;
            vibProgress = 0F;
        }
    }
}