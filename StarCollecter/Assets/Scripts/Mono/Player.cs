using UnityEngine;
using UnityEngine.InputSystem;
using Util;

namespace Mono
{
    /// <summary>
    /// プレイヤー
    /// </summary>
    public class Player : MonoBehaviour
    {
        [Header("速度")]
        [SerializeField] private Vector2 velocity = new(3F, 5F);

        /// <summary>
        /// 移動入力
        /// </summary>
        private InputAction moveAction;

        /// <summary>
        /// 衝突状態
        /// </summary>
        private bool crashState;

        /// <summary>
        /// 衝突速度
        /// </summary>
        private Vector2 crashVelocity;

        void Awake()
        {
            // 入力取得
            Utils.Invoke<PlayerInput>(gameObject, playerInput => moveAction = playerInput.actions.FindAction("Move"));

            // メインカメラの追従対象をプレイヤーに設定
            SetMainCamera();
        }

        void FixedUpdate()
        {
            Utils.Invoke<Rigidbody2D>(gameObject, rb =>
            {
                // 横移動
                Vector2 movement = new(1F, 0F);

                // 縦移動
                movement += moveAction != null ? moveAction.ReadValue<Vector2>() : Vector2.zero;

                // 速度乗算
                movement *= velocity;

                // 速度更新
                rb.linearVelocity = movement;

                // 衝突前の速度保存
                if (!crashState)
                    crashVelocity = rb.linearVelocity;
            });
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            // 左側からの衝突検知
            if (Vector2.Angle(new(-1F, 0F), collision.contacts[0].normal) <= 45F)
            {
                crashState = true;

                // カメラを手放す
                ThrowMainCamera();
            }
        }

        private void OnCollisionExit2D(Collision2D collision)
        {
            crashState = false;

            // メインカメラの追従対象をプレイヤーに設定
            SetMainCamera();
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
        /// カメラの追従対象をプレイヤーに設定
        /// </summary>
        private void SetMainCamera()
        {
            if (Camera.main != null)
            {
                Utils.Invoke<MainCamera>(Camera.main.gameObject, mainCamera => mainCamera.TargetObject = gameObject);
            }
        }

        /// <summary>
        /// カメラを手放す
        /// </summary>
        private void ThrowMainCamera()
        {
            Utils.Invoke<MainCamera>(Camera.main.gameObject, mainCamera =>
            {
                Utils.Invoke<Rigidbody2D>(gameObject, rb => mainCamera.Throw(crashVelocity));
            });
        }
    }
}
