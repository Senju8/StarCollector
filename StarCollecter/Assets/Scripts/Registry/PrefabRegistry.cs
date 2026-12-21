using System.Collections.Generic;
using UnityEngine;

namespace Registry
{
    /// <summary>
    /// プレハブレジストリ
    /// </summary>
    public static class PrefabRegistry
    {
        public const string PREFAB_LOCATION = "Prefabs";

        private static readonly Dictionary<string, GameObject> prefabs = new();

        /// <summary>
        /// プレハブを取得する
        /// </summary>
        /// <param name="path"></param>
        public static GameObject Get(string path)
        {
            GameObject prefab = null;

            if (!string.IsNullOrEmpty(path))
            {
                if (prefabs.ContainsKey(path))
                {
                    prefab = prefabs[path];
                }
                else
                {
                    prefab = Resources.Load<GameObject>($"{PREFAB_LOCATION}/{path}");

                    Debug.Log(prefab);

                    Set(path, prefab);
                }
            }

            return prefab;
        }

        /// <summary>
        /// プレハブを登録する
        /// </summary>
        /// <param name="path"></param>
        /// <param name="prefab"></param>
        private static void Set(string path, GameObject prefab)
        {
            if (!string.IsNullOrEmpty(path))
            {
                if (prefab != null)
                {
                    prefabs[path] = prefab;
                }
                else
                {
                    prefabs.Remove(path);
                }
            }
        }
    }
}
