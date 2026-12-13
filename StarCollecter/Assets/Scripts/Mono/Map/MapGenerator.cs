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
        public readonly Dictionary<string, GameObject> Assets = new();

        /// <summary>
        /// 生成されたステージ
        /// </summary>
        private readonly List<GameObject> generatedStages = new();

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
                    Assets[stage.ID] = stageObject;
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

            if (!string.IsNullOrEmpty(id) && Assets.ContainsKey(id))
            {
                stageObject = Assets[id];
                Assets.Remove(id);
            }

            return stageObject;
        }

        /// <summary>
        /// ステージを生成、連結する
        /// </summary>
        /// <param name="position"></param>
        public void GenerateAndJoin()
        {
            if (!string.IsNullOrEmpty("0") && Assets.ContainsKey("0"))
            {
                GameObject lastStageObject = generatedStages[generatedStages.Count - 1];

                if (!STCUtil.Invoke<Stage>(lastStageObject, stage =>
                {
                    GameObject stageObject = UnityEngine.Object.Instantiate(
                        Assets[stage.Choose(0)],
                        lastStageObject.transform.position + (new Vector3(stage.Size.x, stage.Size.y) / 2.0F),
                        Quaternion.identity
                    );
                }))
                {
                    GameObject stageObject = UnityEngine.Object.Instantiate(
                        Assets["0"],
                        Vector2.zero,
                        Quaternion.identity
                    );
                }
            }
        }
    }
}
