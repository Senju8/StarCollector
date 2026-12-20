using Stage;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;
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
        private MainCamera mainCamera;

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

            Register(new PixelStage(Utils.CreateSprite(32, 32, (texture, x, y, width, height) => new System.Random().NextDouble() < 0.125 ? Utils.Black : default),
                new PixelStage.PixelStageData(
                    "a",
                    1,
                    new StageWeight[] { new("a", 1) },
                    new PixelStage.PixelObjectData[0])));
        }

        void Update()
        {
            float minX = -generationRange;
            float maxX = generationRange;

            if (mainCamera != null)
            {
                if (mainCamera.gameObject == null)
                {
                    mainCamera = null;
                }
                else if (Camera.main != null && Camera.main.gameObject == mainCamera.gameObject)
                {
                    // カメラの描画範囲
                    float cameraRange = Camera.main.orthographicSize * Camera.main.aspect;

                    // カメラの追従対象
                    if (mainCamera.TargetObject != null)
                    {
                        float cameraPos = mainCamera.transform.position.x;
                        float targetPos = mainCamera.TargetObject.transform.position.x;

                        minX += Mathf.Min(cameraPos - cameraRange, targetPos);
                        maxX += Mathf.Max(cameraPos + cameraRange, targetPos);
                    }
                    else
                    {
                        minX += mainCamera.transform.position.x - cameraRange;
                        maxX += mainCamera.transform.position.x + cameraRange;
                    }
                }
            }
            else
            {
                // メインカメラを取得する
                Utils.Invoke<MainCamera>(Camera.main.gameObject, mc => mainCamera = mc);
            }

            generator.Generate(minX, maxX);
        }

        /// <summary>
        /// ステージレジストリ
        /// </summary>
        private class StageRegistry
        {
            private readonly Dictionary<string, IStage> stages = new();
            private readonly Dictionary<string, StageWeight> firsts = new();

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
                                firsts[id] = new(id, weight);
                            }

                            Debug.Log($"ステージ（id: {id}）を登録しました！");
                        }
                        else
                        {
                            stages.Remove(id);
                            firsts.Remove(id);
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
                return IStage.ChooseStage(firsts.Values.ToArray(), seed);
            }
        }

        /// <summary>
        /// ステージジェネレータ
        /// </summary>
        private class StageGenerator : ICombinedTilemap
        {
            private readonly Queue<StageObject> queue = new();

            private StageRegistry registry;
            private System.Random random;
            private int seed;
            private float position;

            /// <summary>
            /// ジェネレータを初期化する
            /// </summary>
            /// <param name="registry"></param>
            /// <param name="firstStageId"></param>
            /// <param name="seed"></param>
            public void Initialize(StageRegistry registry, int seed)
            {
                this.registry = registry;
                this.random = new System.Random(seed);
                this.seed = seed;
                this.position = 0F;
            }

            /// <summary>
            /// 生成範囲を埋め尽くすまでステージを生成して範囲外のステージは破壊する
            /// </summary>
            /// <param name="area"></param>
            public void Generate(float minX, float maxX)
            {
                if (maxX - minX <= 0F)
                    return;

                if (queue.Count <= 0)
                {
                    position = (minX + maxX) / 2F;
                    Generate();

                    return;
                }

                StageObject stageObject;

                while (true)
                {
                    // 破壊
                    stageObject = queue.First();

                    if (stageObject.GameObject == null || stageObject.GameObject.transform.position.x + IStage.WIDTH * IStage.OFFSET < minX)
                    {
                        Destroy();
                        continue;
                    }
                    else
                    {
                        // 生成
                        stageObject = queue.Last();

                        if (stageObject.GameObject != null && stageObject.GameObject.transform.position.x + IStage.WIDTH * IStage.OFFSET < maxX)
                        {
                            Generate();
                            continue;
                        }
                    }

                    break;
                }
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
                float delta = IStage.WIDTH * IStage.OFFSET;
                 
                // 次のステージ
                if (queue.Count > 0)
                {
                    stage = registry[queue.Last().Choose(seed)];
                    offset = new(IStage.WIDTH * IStage.OFFSET, 0F, 0F);
                    delta = IStage.WIDTH;
                }

                // 最初のステージ
                stage ??= registry[registry.ChooseFirst(seed)];

                // ステージ生成
                if (stage != null)
                {
                    queue.Enqueue(stage.Generate(new Vector3(position, 0F, 0F) + offset, seed));
                    seed = random.Next(65536);
                    position += delta;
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

            public bool HasTile(float x, float y)
            {
                return GetTile(x, y) != null;
            }

            public Tile GetTile(float x, float y)
            {
                Tile tile = null;

                StageObject stageObject = StageObject(x);

                if (stageObject != null)
                {
                    Tilemap tilemap = stageObject.Tilemap;

                    if (tilemap != null)
                    {
                        Vector3Int vec3i = new(
                            (int)Math.Floor(x - stageObject.GameObject.transform.position.x),
                            (int)Math.Floor(y - stageObject.GameObject.transform.position.y));

                        if (tilemap.HasTile(vec3i))
                        {
                            tile = tilemap.GetTile(vec3i) as Tile;
                        }
                    }
                }

                return tile;
            }

            public void SetTile(float x, float y, Tile tile)
            {
                StageObject stageObject = StageObject(x);

                if (stageObject != null)
                {
                    Tilemap tilemap = stageObject.Tilemap;

                    if (tilemap != null)
                    {
                        tilemap.SetTile(new(
                            (int)Math.Floor(x - stageObject.GameObject.transform.position.x),
                            (int)Math.Floor(y - stageObject.GameObject.transform.position.y)), tile);
                    }
                }
            }

            private StageObject StageObject(float position)
            {
                foreach (StageObject stageObject in queue)
                {
                    if (stageObject != null && stageObject.GameObject != null)
                    {
                        Vector2 area = stageObject.Area;

                        if (position >= area.x && position <= area.y)
                        {
                            return stageObject;
                        }
                    }
                }

                return null;
            }
        }
    }
}