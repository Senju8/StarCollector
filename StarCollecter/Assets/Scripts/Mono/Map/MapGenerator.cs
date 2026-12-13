using Mono;
using System.Collections.Generic;
using UnityEngine;
using Util;

namespace Map
{
    /// <summary>
    /// マップジェネレータ
    /// </summary>
    public class MapGenerator : MonoBehaviour
    {
        [Header("ステージ")]
        [SerializeField] private GameObject[] stageObjects;

        /// <summary>
        /// ステージ
        /// </summary>
        public readonly Dictionary<string, GameObject> All = new();

        public void Awake()
        {
            // インスタンス登録
            GameInstances.MapGenerator = this;

            // ステージ登録
            if (stageObjects != null)
            {
                foreach (GameObject stageObject in stageObjects)
                {
                    Register(stageObject);
                }
            }
        }

        /// <summary>
        /// <para>ステージを登録する</para>
        /// <para>GameObjectにStageをアタッチしておく必要がある</para>
        /// </summary>
        /// <param name="stageObject"></param>
        public void Register(GameObject stageObject)
        {
            STCUtil.Invoke<Stage>(stageObject, stage =>
            {
                if (!string.IsNullOrEmpty(stage.ID))
                {
                    All[stage.ID] = stageObject;
                }
            });
        }

        /// <summary>
        /// ステージを削除する
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public GameObject Remove(string id)
        {
            GameObject stageObject = null;

            if (!string.IsNullOrEmpty(id) && All.ContainsKey(id))
            {
                stageObject = All[id];
                All.Remove(id);
            }

            return stageObject;
        }

        /// <summary>
        /// ステージを生成する
        /// </summary>
        /// <param name="position"></param>
        public GameObject Generate(string id, Vector3 position)
        {
            GameObject stageObject = null;

            if (!string.IsNullOrEmpty(id) && All.ContainsKey(id))
            {
                stageObject = UnityEngine.Object.Instantiate(All[id], position, Quaternion.identity);
            }

            return stageObject;
        }
    }
}
