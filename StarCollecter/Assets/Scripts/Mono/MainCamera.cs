using System;
using System.ComponentModel;
using UnityEngine;
using Util;

namespace Mono
{
    /// <summary>
    /// <para>メインカメラ</para>
    /// <para>1. TargetObjectプロパティにGameObjectを設定することで追従できる</para>
    /// <para>2. Throwメソッドによりカメラを発射できる（追従を解除し一定の速度でカメラを移動させる）</para>
    /// <para>3. 手ブレ機能搭載（手ブレの有無、速さ、大きさを調整可能）</para>
    /// <para>4. Vibrateメソッドによりカメラを振動させられる</para>
    /// </summary>
    public class MainCamera : MonoBehaviour
    {
        [Header("手ブレ状態")]
        [SerializeField] private bool shakeState = true;

        [Header("手ブレの速さ")]
        [SerializeField] private float shakeSpeed = 50F;

        [Header("手ブレの大きさ")]
        [SerializeField] private Vector2 shakeScale = new(0.25F, 0.125F);

        [Header("発射速度")]
        [SerializeField] private Vector2 throwingSpeed = new(0.5F, 0.5F);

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

        private float cameraRangeScale = 1.25F;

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

            // カメラ状態更新
            if (moveState)
            {
                moveElapsedTime += Time.fixedDeltaTime;
                moveProgress = moveDuration > 0F ? Mathf.Clamp(Mathf.SmoothStep(0F, 1F, moveElapsedTime / moveDuration), 0F, 1F) : 1F;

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
                float step = 0F;

                targetObject = null;

                if (value != null && value != gameObject)
                {
                    targetObject = value;
                    step = Mathf.Clamp(1F - ((Vector2) targetObject.transform.position - basePos).sqrMagnitude, 0F, 1F);

                    if (thrownObject != null)
                    {
                        UnityEngine.Object.Destroy(thrownObject);
                        thrownObject = null;
                    }

                    Debug.Log($"メインカメラの追従対象を{targetObject.name}に設定しました！");
                }

                Move(step);
            }
        }

        private void Move(float step)
        {
            step = Mathf.Clamp(step, 0F, 1F);

            moveState = true;
            moveElapsedTime = moveDuration * step;
            moveProgress = step;
            oldBasePos = basePos;
        }

        /// <summary>
        /// 追従を解除しカメラを一定速度で移動させる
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
                rb.position = thrownObject.transform.position = basePos;
                rb.linearVelocity = velocity * throwingSpeed;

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

        public bool IsInCamera(GameObject gameObject)
        {
            if (gameObject != null)
            {
                if (this.gameObject.TryGetComponent<Camera>(out var camera))
                {
                    Vector3 vpPos = camera.WorldToViewportPoint(gameObject.transform.position);
                    float i = vpPos.x * 2F - 1F;
                    float j = vpPos.y * 2F - 1F;
                    float k = vpPos.z;

                    return
                        i >= -cameraRangeScale && i <= cameraRangeScale &&
                        j >= -cameraRangeScale && j <= cameraRangeScale &&
                        k > 0;
                }
            }

            return false;
        }

        /// <summary>
        /// 手ブレ状態
        /// </summary>
        public bool ShakeState
        {
            get { return shakeState; }
            set { shakeState = value; }
        }

        /// <summary>
        /// 手ブレの速さ
        /// </summary>
        public float ShakeSpeed
        {
            get { return shakeSpeed; }
            set { shakeSpeed = value; }
        }

        /// <summary>
        /// 手ブレの大きさ
        /// </summary>
        public Vector2 ShakeScale
        {
            get { return shakeScale; }
            set { shakeScale = value; }
        }

        /// <summary>
        /// 発射速度
        /// </summary>
        public Vector2 ThrowingSpeed
        {
            get { return throwingSpeed; }
            set { throwingSpeed = value; }
        }
    }
}