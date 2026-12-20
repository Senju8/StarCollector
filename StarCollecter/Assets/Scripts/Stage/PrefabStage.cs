using Stage;
using UnityEngine;
using UnityEngine.Tilemaps;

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

        public StageObject Generate(Vector3 position, int seed)
        {
            GameObject stageObject = UnityEngine.Object.Instantiate(gameObject, position, Quaternion.identity);
            Tilemap tilemap = stageObject.GetComponentInChildren<Tilemap>();

            return new StageObject(this, stageObject, tilemap);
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
