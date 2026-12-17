using Stage;
using UnityEngine;

namespace Mono
{
    /// <summary>
    /// ステージの定義
    /// </summary>
    public class StageDefinition : MonoBehaviour, IStage
    {
        [Header("ID")]
        [SerializeField] private string id;

        [Header("幅")]
        [SerializeField] private float width = 32F;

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

        public float Width()
        {
            return width;
        }

        public StageWeight[] Weights()
        {
            return weights;
        }
    }
}
