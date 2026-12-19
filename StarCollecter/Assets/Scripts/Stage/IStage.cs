using System.Linq;
using UnityEngine;

namespace Stage
{
    /// <summary>
    /// ステージ
    /// </summary>
    public interface IStage
    {
        /// <summary>
        /// ステージを生成確率に沿って選択する
        /// </summary>
        /// <param name="seed"></param>
        /// <returns></returns>
        public static string ChooseStage(IStage stage, int seed)
        {
            StageWeight[] weights = stage.Weights();
            int totalWeight = weights != null ? weights.Sum(weight => weight != null ? weight.Weight : 0) : 0;

            if (totalWeight > 0)
            {
                int pos = new System.Random(seed).Next(totalWeight);
                int total = 0;

                foreach (StageWeight weight in weights)
                {
                    if (weight == null)
                    {
                        continue;
                    }

                    total += weight.Weight;

                    if (pos < total)
                    {
                        return weight.Id;
                    }
                }
            }

            return "";
        }

        /// <summary>
        /// ステージを生成する
        /// </summary>
        /// <param name="position"></param>
        /// <param name="seed"></param>
        /// <returns></returns>
        GameObject Generate(Vector3 position, int seed);

        /// <summary>
        /// ID
        /// </summary>
        /// <returns></returns>
        string Id();

        /// <summary>
        /// 幅
        /// </summary>
        /// <returns></returns>
        float Width()
        {
            return 32F;
        }

        /// <summary>
        /// このステージが最初に生成される確率
        /// </summary>
        /// <returns></returns>
        int FirstWeight()
        {
            return 0;
        }

        /// <summary>
        /// 次に生成されるステージの確率
        /// </summary>
        /// <returns></returns>
        StageWeight[] Weights()
        {
            return new StageWeight[0];
        }
    }
}
