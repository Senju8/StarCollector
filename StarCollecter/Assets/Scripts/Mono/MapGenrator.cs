using Stage;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Mono
{
    /// <summary>
    /// マップジェネレータ
    /// </summary>
    public class MapGenerator : MonoBehaviour
    {
        [Header("ステージ")]
        [SerializeField] private GameObject[] stageObjects;

        /// <summary>
        /// 登録されたステージ
        /// </summary>
        private readonly StageRegistry registry = new();

        /// <summary>
        /// ステージジェネレータ
        /// </summary>
        private readonly StageGenerator generator = new();

        /// <summary>
        /// ステージクリエイタ
        /// </summary>
        private readonly StageCreator stageCreator = new();

        /// <summary>
        /// ステージを登録する
        /// </summary>
        /// <param name="stage"></param>
        public void Register(IStage stage)
        {
            registry[stage.Id()] = stage;
        }

        /// <summary>
        /// マップ先端にステージに生成する
        /// </summary>
        public void Generate()
        {
            generator.Generate(transform.position);
        }

        /// <summary>
        /// マップ後端のステージを破壊する
        /// </summary>
        public void Destroy()
        {
            generator.Destroy();
        }

        void Awake()
        {
            // ジェネレータ初期化
            generator.Initialize(registry, 0);
        }

        /// <summary>
        /// ステージレジストリ
        /// </summary>
        private class StageRegistry
        {
            private readonly Dictionary<string, IStage> stages = new();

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
                    if (!string.IsNullOrEmpty(id) && !stages.ContainsKey(id))
                    {
                        if (value != null)
                        {
                            stages[id] = value;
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
        }

        /// <summary>
        /// ステージジェネレータ
        /// </summary>
        private class StageGenerator
        {
            private readonly Queue<StageObject> queue = new();

            private StageRegistry registry;
            private string firstStageId;
            private int randomSeed;
            private float stagePosition;

            /// <summary>
            /// ジェネレータを初期化する
            /// </summary>
            /// <param name="registry"></param>
            /// <param name="firstStageId"></param>
            /// <param name="randomSeed"></param>
            public void Initialize(StageRegistry registry, int randomSeed)
            {
                this.registry = registry;
                this.randomSeed = randomSeed;
                this.stagePosition = 0F;
            }

            /// <summary>
            /// ステージを生成しキューに追加
            /// </summary>
            public void Generate(Vector3 origin)
            {
                if (registry == null || registry[firstStageId] == null)
                    return;

                IStage stage = registry[firstStageId];
                Vector3 offset = Vector3.zero;
                float step = stage.Width() / 2F;

                if (queue.Count > 0)
                {
                    stage = registry[IStage.ChooseStage(queue.Last().Stage, randomSeed)] ?? stage;
                    offset = new(stage.Width() / 2F, 0F, 0F);
                    step = stage.Width();
                }

                queue.Enqueue(StageObject.Generate(stage, origin + new Vector3(stagePosition, 0F, 0F) + offset, randomSeed));
                stagePosition += step;
            }

            /// <summary>
            /// ステージを破壊しキューから削除
            /// </summary>
            public void Destroy()
            {
                if (queue.Count > 0)
                {
                    queue.Dequeue().Destory();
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