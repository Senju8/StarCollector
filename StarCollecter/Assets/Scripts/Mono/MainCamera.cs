using System;
using System.ComponentModel;
using Unity.VisualScripting;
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

        [Header("速度係数")]
        [SerializeField] private Vector2 throwingSpeed = new(0.5F, 0.5F);

        [Header("移動範囲（Y軸）")]
        [SerializeField] private float maxAltitude = 16F;

        private Vector2 oldBasePos;
        private Vector2 basePos;

        private float oldSize;
        private float size;
        private float watchSize;

        private GameObject targetObject;
        private GameObject watchObject;
        private GameObject thrownObject;

        private bool stopState;
        private float stopDuration = 1F;
        private float stopElapsedTime;
        private float stopProgress = 1F;
        private Vector2 stopPos;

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

        private bool resizeState;
        private float resizeDuration = 1F;
        private float resizeElapsedTime;
        private float resizeProgress = 1F;

        private float cameraRangeScale = 1.25F;

        private Camera camera;

        void Awake()
        {
            // カメラ取得
            TryGetComponent(out camera);

            // 初期化
            oldBasePos = basePos = transform.position;
            oldSize = size = camera != null ? camera.orthographicSize : 5F;
        }

        void FixedUpdate()
        {
            // 追従
            Vector2 nextBasePos = basePos;

            if (thrownObject != null && thrownObject.activeInHierarchy)
            {
                nextBasePos = thrownObject.transform.position;
            }
            else if (targetObject != null)
            {
                nextBasePos = targetObject.transform.position;
            }

            basePos = Vector2.Lerp(oldBasePos, nextBasePos, moveProgress);

            // 停止
            if (stopState)
            {
                basePos = Vector2.Lerp(stopPos, basePos, stopProgress);
            }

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
            float height = Camera.main.orthographicSize;

            transform.position = new(cameraPos.x,
                height <= maxAltitude ? Mathf.Clamp(cameraPos.y, -maxAltitude + height, maxAltitude - height) : 0F,
                transform.position.z);

            // カメラサイズ更新
            if (watchObject != null && watchSize > size && CanWatchInViewport(8F))
            {
                Resize(watchSize);
            }

            if (camera != null)
            {
                camera.orthographicSize = Mathf.Lerp(oldSize, size, resizeProgress);
            }

            // カメラ状態更新
            if (stopState)
            {
                stopElapsedTime += Time.fixedDeltaTime;
                stopProgress = stopDuration > 0F ? Mathf.Clamp(stopElapsedTime / stopDuration, 0F, 1F) : 1F;

                if (stopProgress >= 1F)
                {
                    stopState = false;
                    stopElapsedTime = stopDuration;
                }
            }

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

            if (resizeState)
            {
                resizeElapsedTime += Time.fixedDeltaTime;
                resizeProgress = resizeDuration > 0F ? Mathf.Clamp(Mathf.SmoothStep(0F, 1F, resizeElapsedTime / resizeDuration), 0F, 1F) : 1F;

                if (resizeProgress >= 1F)
                {
                    resizeState = false;
                    resizeElapsedTime = resizeDuration;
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
        /// カメラを現在位置で一瞬だけ止める
        /// </summary>
        /// <param name="duration"></param>
        public void Stop(float duration = 1F)
        {
            stopState = true;
            stopDuration = duration;
            stopElapsedTime = 0F;
            stopProgress = 0F;
            stopPos = basePos;
        }

        private void Move(float step = 0F)
        {
            step = Math.Clamp(step, 0F, 1F);

            moveState = true;
            moveElapsedTime = moveDuration * step;
            moveProgress = step;
            oldBasePos = basePos;
        }

        private void Resize(float size)
        {
            if (camera != null && this.size != size)
            {
                resizeState = true;
                resizeElapsedTime = 0F;
                resizeProgress = 1F;
                oldSize = camera.orthographicSize;
                this.size = size;
            }
        }

        /// <summary>
        /// 追従対象がカメラに映っているかどうか
        /// </summary>
        /// <returns></returns>
        public bool IsTargetInViewport()
        {
            return IsInViewport(targetObject);
        }

        /// <summary>
        /// 撮影対象がカメラに映っているかどうか
        /// </summary>
        /// <param name="extraScale"></param>
        /// <returns></returns>
        public bool CanWatchInViewport(float extraScale)
        {
            return IsInViewport(watchObject, extraScale);
        }

        /// <summary>
        /// GameObjectがカメラに映っているかどうか
        /// </summary>
        /// <param name="gameObject"></param>
        /// <returns></returns>
        public bool IsInViewport(GameObject gameObject, float extraScale = 1F)
        {
            if (gameObject != null && camera != null)
            {
                Vector3 vpPos = camera.WorldToViewportPoint(gameObject.transform.position);
                float i = vpPos.x * 2F - 1F;
                float j = vpPos.y * 2F - 1F;
                float k = vpPos.z;

                float scale = cameraRangeScale * extraScale;

                return
                    i >= -scale && i <= scale &&
                    j >= -scale && j <= scale &&
                    k > 0;
            }

            return false;
        }

        /// <summary>
        /// 追従を解除しカメラを一定速度で移動させる
        /// </summary>
        /// <param name="state"></param>
        public void Throw(Vector2 velocity = default)
        {
            thrownObject = thrownObject != null ? thrownObject : new("Thrown Camera");

            if (thrownObject != null)
            {
                thrownObject.SetActive(true);

                Rigidbody2D rb = thrownObject.GetOrAddComponent<Rigidbody2D>();

                rb.linearDamping = 0;
                rb.angularDamping = 0F;
                rb.gravityScale = 0F;
                rb.position = thrownObject.transform.position = basePos;
                rb.linearVelocity = velocity * throwingSpeed;

                Move(1F);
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
        /// 速度係数
        /// </summary>
        public Vector2 ThrowingSpeed
        {
            get { return throwingSpeed; }
            set { throwingSpeed = value; }
        }

        /// <summary>
        /// 追従対象
        /// </summary>
        public GameObject TargetObject
        {
            get { return targetObject; }
            set
            {
                targetObject = null;

                if (value != null && value != gameObject && value != targetObject)
                {
                    targetObject = value;

                    if (thrownObject != null)
                        thrownObject.SetActive(false);

                    Debug.Log($"メインカメラの追従対象を{targetObject.name}に設定しました！");
                }

                Move();
            }
        }

        /// <summary>
        /// 撮影対象
        /// </summary>
        public GameObject WatchObject
        {
            get { return watchObject; }
            set
            {
                watchObject = null;

                if (
                    value != null &&
                    value != gameObject &&
                    value != watchObject &&
                    value.TryGetComponent<Collider2D>(out var col))
                {
                    float height = Math.Abs(col.bounds.max.y - col.bounds.min.y);

                    if (height > size)
                    {
                        watchObject = value;
                        watchSize = size;

                        Debug.Log($"メインカメラの撮影対象を{watchObject.name}に設定しました！");
                    }
                }
            }
        }
    }
}