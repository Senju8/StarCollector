using System;
using UnityEngine;

namespace Util
{
    /// <summary>
    /// ユーティリティ
    /// </summary>
    public static class STCUtil
    {
        /// <summary>
        /// A、Bの内積
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <returns></returns>
        public static float Dot(Vector2 a, Vector2 b)
        {
            return a.x * b.x + a.y * b.y;
        }

        /// <summary>
        /// A、B間の角度
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <returns></returns>
        public static float Angle(Vector2 a, Vector2 b)
        {
            return Mathf.Acos(Math.Clamp(Dot(a.normalized, b.normalized), -1, 1)) * Mathf.Rad2Deg;
        }

        /// <summary>
        /// 角度からベクトルを生成
        /// </summary>
        /// <param name="angle"></param>
        /// <returns></returns>
        public static Vector2 FromAngle(float angle)
        {
            angle *= Mathf.Deg2Rad;

            return new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
        }

        /// <summary>
        /// A、B間の距離
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <returns></returns>
        public static float Distance(Vector3 a, Vector3 b)
        {
            return (b - a).magnitude;
        }

        /// <summary>
        /// A、B間の距離の二乗
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <returns></returns>
        public static float SqrDistance(Vector3 a, Vector3 b)
        {
            return (b - a).sqrMagnitude;
        }

        /// <summary>
        /// AからBへの方向
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <returns></returns>
        public static Vector2 Direction(Vector2 a, Vector2 b)
        {
            Vector2 d = b - a;
            float length = d.magnitude;

            return length > 0F ? d / length : Vector2.zero;
        }

        /// <summary>
        /// A、B間の線形補間
        /// </summary>
        /// <param name="step"></param>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <returns></returns>
        public static float Lerp(float step, float a, float b)
        {
            return a + (b - a) * step;
        }

        /// <summary>
        /// A、B間の線形補間
        /// </summary>
        /// <param name="step"></param>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <returns></returns>
        public static Vector3 Lerp(float step, Vector3 a, Vector3 b)
        {
            return a + (b - a) * step;
        }

        /// <summary>
        /// 0～1の入力を滑らかな補間に変換する
        /// </summary>
        /// <param name="x"></param>
        /// <returns></returns>
        public static float SmoothStep(float x)
        {
            x = Math.Clamp(x, 0, 1);

            return Math.Clamp(x * x * (3 - x * 2), 0, 1);
        }

        /// <summary>
        /// 0～1の入力を滑らかな補間に変換する
        /// </summary>
        /// <param name="x"></param>
        /// <returns></returns>
        public static float SmoothStep2(float x)
        {
            x = Math.Clamp(x, 0, 1);

            return SmoothStep(1 - Math.Abs(x * 2 - 1));
        }

        /// <summary>
        /// <para>GameObjectからComponentを取得し、Actionを実行する</para>
        /// <para>実行できた場合はtrue、そうでない場合はfalseを返す</para>
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="gameObject"></param>
        /// <param name="action"></param>
        /// <returns></returns>
        public static bool Invoke<T>(GameObject gameObject, Action<T> action) where T : Component
        {
            if (gameObject != null && action != null)
            {
                T component = gameObject.GetComponent<T>();

                if (component != null)
                {
                    action.Invoke(component);

                    return true;
                }
            }

            return false;
        }
    }
}