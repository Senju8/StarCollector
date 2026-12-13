using System;
using UnityEditor.Rendering;
using UnityEngine;
using Util;

namespace Mono
{
    /// <summary>
    /// メインカメラ
    /// </summary>
    public class MainCamera : STCObject
    {
        /// <summary>
        /// 振動回転角度
        /// </summary>
        public const float VIB_ROT = 144F;

        [Header("追従タイプ")]
        [SerializeField] private FollowingType type = FollowingType.HorizontalFollowing;

        [Header("振動の強さ")]
        [SerializeField] private Vector2 vibrationScale = new(0.25F, 0.25F);

        [Header("振動の速さ")]
        [SerializeField] private float vibrationSpeed = 3000F;

        [Header("手ブレ有効")]
        [SerializeField] private bool shakeState = true;

        [Header("手ブレの強さ")]
        [SerializeField] private Vector2 shakeScale = new(0.25F, 0.25F);

        [Header("手ブレの速さ")]
        [SerializeField] private float shakeSpeed = 50F;

        [Header("減速時間")]
        [SerializeField] private float slowFrame = 1F;

        [Header("速度係数（減速状態）")]
        [SerializeField] private float slowVelocityScale = 0.375F;

        [Header("プレイヤー生存範囲")]
        [SerializeField] private float playerAppearingRange = 1.25F;

        /// <summary>
        /// 追従タイプ
        /// </summary>
        public FollowingType Type
        {
            get { return type; }
            set { type = value; }
        }

        /// <summary>
        /// 振動の強さ
        /// </summary>
        public Vector2 VibrationScale
        {
            get { return vibrationScale; }
            set { vibrationScale = value; }
        }

        /// <summary>
        /// 振動の強さ
        /// </summary>
        public float VibrationSpeed
        {
            get { return vibrationSpeed; }
            set { vibrationSpeed = value; }
        }

        /// <summary>
        /// 手ブレ有効
        /// </summary>
        public bool ShakeState
        {
            get { return shakeState; }
            set { shakeState = true; }
        }

        /// <summary>
        /// 手ブレの強さ
        /// </summary>
        public Vector2 ShakeScale
        {
            get { return shakeScale; }
            set { shakeScale = value; }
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
        /// 減速状態
        /// </summary>
        public bool SlowState
        {
            get { return slowState; }
            set { slowState = value; }
        }

        /// <summary>
        /// 減速アニメーション時間
        /// </summary>
        public float SlowFrame
        {
            get { return slowFrame; }
            set { slowFrame = Math.Max(0, value); }
        }

        /// <summary>
        /// 経過減速アニメーション時間
        /// </summary>
        public float SlowStep
        {
            get { return slowStep; }
            set { slowStep = Math.Clamp(value, 0, slowFrame); }
        }

        /// <summary>
        /// 速度係数（減速状態）
        /// </summary>
        public float SlowVelocityScale
        {
            get { return slowVelocityScale; }
            set { slowVelocityScale = value; }
        }

        /// <summary>
        /// プレイヤー生存範囲
        /// </summary>
        public float PlayerAppearingRange
        {
            get { return playerAppearingRange; }
            set { playerAppearingRange = Math.Max(0, value); }
        }

        /// <summary>
        /// 振動状態
        /// </summary>
        public bool VibrationState => vibrationStep > 0;

        /// <summary>
        /// 振動補間係数
        /// </summary>
        public float VibrationLevel => vibrationFrame > 0 ? Math.Clamp(vibrationStep / vibrationFrame, 0, 1) : 0;

        /// <summary>
        /// 減速補間係数
        /// </summary>
        public float SlowLevel => SlowFrame > 0 ? Math.Clamp(SlowStep / SlowFrame, 0, 1) : 0;

        /// <summary>
        /// プレイヤーがカメラに映っているかどうか
        /// </summary>
        public bool IsPlayerAppearing => isPlayerAppearing;

        private float vibrationFrame;
        private float vibrationStep;

        private bool slowState;
        private float slowStep;

        private Vector3 basePos;

        private bool isPlayerAppearing;

        public new void Awake()
        {
            // ベース位置初期化
            basePos = transform.position;

            // インスタンス登録
            STCInstance.MainCamera = this;

            base.Awake();
        }

        public new void Update()
        {
            // 振動時間更新
            if (VibrationState)
            {
                vibrationStep -= STCTimer.DeltaTime;
            }
            else if (new System.Random().NextDouble() < 0.01D)
            {
                Vibrate(1, 0.5F);
            }

            // 減速時間更新
            if (SlowState)
            {
                SlowStep = SlowFrame;
            }
            else
            {
                SlowStep -= STCTimer.DeltaTime;
            }

            base.Update();
        }

        public new void FixedUpdate()
        {
            // プレイヤー追従
            if (STCInstance.Player != null)
            {
                Player player = STCInstance.Player;

                // プレイヤー生存チェック
                STCUtil.Invoke<Camera>(gameObject, camera =>
                {
                    Vector3 viewportPos = camera.WorldToViewportPoint(player.transform.position) * 2F - new Vector3(1F, 1F, 0F);

                    isPlayerAppearing =
                        Math.Abs(viewportPos.x) < PlayerAppearingRange &&
                        Math.Abs(viewportPos.y) < PlayerAppearingRange &&
                        viewportPos.z > 0F;
                });

                // 速度更新
                data.Velocity = new(player.HorizontalSpeed, 0F);

                SlowState = player.CollidingState && Math.Abs(STCUtil.Angle(new Vector2(1F, 0F), player.CollidingDirection)) <= 45;

                if (SlowState)
                {
                    data.VelocityScale = new(SlowVelocityScale, SlowVelocityScale);
                }

                // 位置更新
                Vector2 velocity = data.EffectiveVelocity * STCTimer.FixedDeltaTime;

                Vector3 followingPos;

                switch (Type)
                {
                    case FollowingType.Following:
                        followingPos = new(player.transform.position.x, player.transform.position.y, basePos.z);
                        break;
                    case FollowingType.HorizontalFollowing:
                        followingPos = new(player.transform.position.x, basePos.y, basePos.z);
                        break;
                    default:
                        followingPos = basePos;
                        break;
                }

                Vector3 slowPos = basePos + new Vector3(velocity.x, velocity.y);

                basePos = STCUtil.Lerp(STCUtil.SmoothStep(SlowLevel), followingPos, slowPos);
            }
            else
            {
                // 摩擦
                data.Velocity *= Mathf.Pow(data.Friction, STCTimer.TimeScale);
                data.VelocityScale = new(1, 1);
            }

            transform.position = basePos;

            // 振動
            if (VibrationState)
            {
                float vibrationAngle = Time.time * STCTimer.TimeScale * VibrationSpeed;
                float vibrationDelta = vibrationAngle % VIB_ROT;
                Vector2 vibrationScale = VibrationScale * Mathf.Sin(VibrationLevel * Mathf.PI);

                vibrationAngle -= vibrationDelta;

                transform.position += STCUtil.Lerp(vibrationDelta / VIB_ROT, STCUtil.FromAngle(vibrationAngle) * vibrationScale, STCUtil.FromAngle(vibrationAngle + VIB_ROT) * vibrationScale);
            }

            // 手ブレ
            if (ShakeState)
            {
                float shakeAngle = Time.time * STCTimer.TimeScale * ShakeSpeed * Mathf.Deg2Rad;
                Vector2 shakeScale = ShakeScale;

                transform.position += new Vector3(Mathf.Cos(shakeAngle) * shakeScale.x, Mathf.Sin(shakeAngle * 2F) * shakeScale.y, 0F);
            }
        }

        /// <summary>
        /// カメラを振動させる
        /// </summary>
        /// <param name="frame"></param>
        public void Vibrate(float frame, float offset = 0F)
        {
            vibrationFrame = Math.Max(0F, frame);
            vibrationStep = vibrationFrame * (1F - offset);
        }

        [Serializable]
        public enum FollowingType
        {
            Static,
            Following,
            HorizontalFollowing
        }
    }
}
