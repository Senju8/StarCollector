using System.Linq;
using UnityEngine;

namespace Mono
{
    /// <summary>
    /// ステージ
    /// </summary>
    public class Stage : MonoBehaviour
    {
        [Header("ID")]
        [SerializeField] private string id;

        [Header("サイズ（タイル単位）")]
        [SerializeField] private Vector2Int size = new(32, 32);

        [Header("次に生成されるステージ")]
        [SerializeField] private StageWeight[] nextStages;

        /// <summary>
        /// ID
        /// </summary>
        public string ID => id;

        /// <summary>
        /// サイズ（タイル単位）
        /// </summary>
        public Vector2Int Size => size;

        /// <summary>
        /// 重さの合計値
        /// </summary>
        public int TotalWeight
        {
            get
            {
                if (totalWeight < 0)
                {
                    totalWeight = nextStages != null ? nextStages.Sum(stage => stage != null ? stage.Weight : 0) : 0;
                }

                return totalWeight;
            }
        }

        private int totalWeight = -1;

        /// <summary>
        /// 次に生成されるステージを重さからランダムに選択する
        /// </summary>
        /// <param name="seed"></param>
        /// <returns></returns>
        public string Choose(int seed)
        {
            int totalWeight = nextStages != null ? nextStages.Sum(stage => stage != null ? stage.Weight : 0) : 0;

            if (totalWeight > 0)
            {
                int chosenPos = new System.Random(seed).Next(totalWeight);
                int stagePos = 0;

                foreach (StageWeight stage in nextStages)
                {
                    if (stage != null)
                    {
                        stagePos += stage.Weight;
                        
                        if (stagePos >= chosenPos)
                        {
                            return stage.ID;
                        }
                    }
                }
            }

            return "";
        }
    }
}