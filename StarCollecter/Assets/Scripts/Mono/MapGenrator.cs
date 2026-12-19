using Stage;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Util;

namespace Mono
{
    /// <summary>
    /// マップジェネレータ
    /// </summary>
    public class MapGenerator : MonoBehaviour
    {
        [Header("ステージ")]
        [SerializeField] private GameObject[] stageObjects;

        [Header("生成範囲")]
        [SerializeField] private float generationRange = 256F;

        /// <summary>
        /// 登録されたステージ
        /// </summary>
        private readonly StageRegistry registry = new();

        /// <summary>
        /// ステージジェネレータ
        /// </summary>
        private readonly StageGenerator generator = new();

        /// <summary>
        /// メインカメラ
        /// </summary>
        private MainCamera camera;

        /// <summary>
        /// 生成範囲
        /// </summary>
        private Vector2 genArea;

        /// <summary>
        /// ステージを登録する
        /// </summary>
        /// <param name="stage"></param>
        public void Register(IStage stage)
        {
            registry[stage.Id()] = stage;
        }

        void Awake()
        {
            // ジェネレータ初期化
            generator.Initialize(registry, 0);
        }

        void Update()
        {
            float minX = -generationRange;
            float maxX = generationRange;

            // カメラ取得
            if (camera == null)
            {
                Utils.Invoke<MainCamera>(Camera.main.gameObject, c =>
                {
                    camera = c;

                    if (camera.TargetObject != null)
                    {
                        float cameraPos = camera.transform.position.x;
                        float targetPos = camera.TargetObject.transform.position.x;

                        minX += Mathf.Min(cameraPos, targetPos);
                        maxX += Mathf.Max(cameraPos, targetPos);
                    }
                    else
                    {
                        minX += camera.transform.position.x;
                        maxX += camera.transform.position.x;
                    }
                });
            }
            else if (camera.gameObject != null)
            {
                camera = null;
            }

            generator.Generate(minX, maxX);
        }

        /// <summary>
        /// ステージレジストリ
        /// </summary>
        private class StageRegistry
        {
            private readonly Dictionary<string, IStage> stages = new();
            private readonly List<StageWeight> firsts = new();

            public IStage this[string id]
            {
                get
                {
                    IStage stage = null;

                    if (!string.IsNullOrEmpty(id) && stages.ContainsKey(id))
                    {
                        stage = stages[id];
                    }

                    return stage;
                }

                set
                {
                    if (!string.IsNullOrEmpty(id))
                    {
                        if (value != null)
                        {
                            stages[id] = value;

                            int weight = value.FirstWeight();
                            if (weight > 0)
                            {
                                firsts.Add(new StageWeight(id, weight));
                            }

                            Debug.Log($"ステージ（id: {id}）を登録しました！");
                        }
                        else
                        {
                            stages.Remove(id);
                            Debug.Log($"ステージ（id: {id}）を削除しました！");
                        }
                    }
                }
            }

            /// <summary>
            /// 最初のステージを生成確率に沿って選択する
            /// </summary>
            /// <param name="seed"></param>
            /// <returns></returns>
            public string ChooseFirst(int seed)
            {
                return IStage.ChooseStage(firsts.ToArray(), seed);
            }
        }

        /// <summary>
        /// ステージジェネレータ
        /// </summary>
        private class StageGenerator
        {
            private readonly Queue<StageObject> queue = new();

            private StageRegistry registry;
            private System.Random random;
            private int seed;
            private float genPos;

            /// <summary>
            /// ジェネレータを初期化する
            /// </summary>
            /// <param name="registry"></param>
            /// <param name="firstStageId"></param>
            /// <param name="seed"></param>
            public void Initialize(StageRegistry registry, int seed)
            {
                this.registry = registry;
                this.random = new(seed);
                this.seed = seed;
                this.genPos = 0F;
            }

            /// <summary>
            /// 生成範囲内が埋まるまでステージを生成して範囲外のステージは破壊する
            /// </summary>
            /// <param name="area"></param>
            public void Generate(float minX, float maxX)
            {
                if (maxX - minX <= 0)
                    return;

                if (queue.Count <= 0)
                {
                    genPos = (minX + maxX) / 2F;
                    Generate();

                    return;
                }

                StageObject stageObject;

                do
                {
                    stageObject = queue.First();

                    if (stageObject.GameObject == null || stageObject.GameObject.transform.position.x + IStage.WIDTH / 2F < minX)
                    {
                        // 破壊
                        Destroy();
                        continue;
                    }
                    else
                    {
                        // 生成
                        stageObject = queue.Last();

                        if (stageObject.GameObject != null && stageObject.GameObject.transform.position.x + IStage.WIDTH / 2F < maxX)
                        {
                            Generate();
                            continue;
                        }
                    }

                    break;
                }
                while (true);
            }

            /// <summary>
            /// ステージを生成しキューに追加
            /// </summary>
            private void Generate()
            {
                if (registry == null)
                    return;

                IStage stage = null;
                Vector3 offset = Vector3.zero;
                float delta = IStage.WIDTH / 2F;

                // 次のステージ
                if (queue.Count > 0)
                {
                    stage = registry[IStage.ChooseStage(queue.Last().Stage.Weights(), seed)];
                    offset = new(IStage.WIDTH / 2F, 0F, 0F);
                    delta = IStage.WIDTH;
                }

                // 最初のステージ
                stage ??= registry[registry.ChooseFirst(seed)];

                // ステージ生成
                if (stage != null)
                {
                    queue.Enqueue(StageObject.Generate(stage, new Vector3(genPos, 0F, 0F) + offset, seed));
                    seed += new System.Random(seed).Next(8) + 1;
                    genPos += delta;
                }
            }

            /// <summary>
            /// ステージを破壊しキューから削除
            /// </summary>
            private void Destroy()
            {
                if (queue.Count > 0)
                {
                    queue.Dequeue()?.Destory();
                }
            }

            /// <summary>
            /// 生成されたステージ
            /// </summary>
            private class StageObject
            {
                private GameObject gameObject;
                private IStage stage;

                /// <summary>
                /// GameObject
                /// </summary>
                public GameObject GameObject => gameObject;

                /// <summary>
                /// ステージ
                /// </summary>
                public IStage Stage => stage;

                /// <summary>
                /// ステージからGameObjectを生成しStageObjectを返す
                /// </summary>
                /// <param name="stage"></param>
                /// <param name="position"></param>
                /// <param name="seed"></param>
                /// <returns></returns>
                public static StageObject Generate(IStage stage, Vector3 position, int seed)
                {
                    return new(stage.Generate(position, seed), stage);
                }

                private StageObject(GameObject gameObject, IStage stage)
                {
                    this.gameObject = gameObject;
                    this.stage = stage;
                }

                /// <summary>
                /// StageObjectを破壊する
                /// </summary>
                public void Destory()
                {
                    if (gameObject != null)
                    {
                        UnityEngine.Object.Destroy(gameObject);

                        gameObject = null;
                        stage = null;
                    }
                }
            }
        }
    }
}