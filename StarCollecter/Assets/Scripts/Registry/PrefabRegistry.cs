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
        /// プレハブが登録されているかどうか
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public static bool Has(string path)
        {
            return Get(path) != null;
        }

        /// <summary>
        /// プレハブを取得する
        /// </summary>
        /// <param name="path"></param>
        public static GameObject Get(string path)
        {
            GameObject prefab = null;

            if (!string.IsNullOrEmpty(path) && prefabs.ContainsKey(path))
            {
                prefab = prefabs[path];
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

        /// <summary>
        /// アセットからプレハブをロードして登録する
        /// </summary>
        /// <param name="path"></param>
        public static void Load(string path)
        {
            if (!string.IsNullOrEmpty(path) && !prefabs.ContainsKey(path))
            {
                Set(path, Resources.Load<GameObject>($"{PREFAB_LOCATION}/{path}"));
            }
        }
    }
}
