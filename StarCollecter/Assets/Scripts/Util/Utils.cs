using System;
using UnityEngine;

namespace Util
{
    /// <summary>
    /// ユーティリティ
    /// </summary>
    public static class Utils
    {
        /// <summary>
        /// <para>GameObjectにアタッチされたComponentを取得してActionを実行する</para>
        /// <para>GameObjectにComponentが存在しActionを実行できた場合はtrueを返す</para>
        /// <para>そうでなければfalseを返す</para>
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
