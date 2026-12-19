using Stage;
using UnityEngine;

namespace Mono
{
    /// <summary>
    /// プレハブステージ
    /// </summary>
    public class PrefabStage : MonoBehaviour, IStage
    {
        [Header("ID")]
        [SerializeField] private string id = "";

        [Header("生成確率")]
        [SerializeField] private StageWeight[] weights;

        public GameObject Generate(Vector3 position, int seed)
        {
            GameObject stageObject = UnityEngine.Object.Instantiate(gameObject, position, Quaternion.identity);

            return stageObject;
        }

        public string Id()
        {
            return id;
        }

        public StageWeight[] Weights()
        {
            return weights;
        }
    }
}
