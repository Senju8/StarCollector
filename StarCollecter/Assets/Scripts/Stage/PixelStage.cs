using Registry;
using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;
using Util;

namespace Stage
{
    /// <summary>
    /// ピクセルステージ
    /// </summary>
    public class PixelStage : IStage
    {
        private static readonly TileSpawner tileSpawner;
        private static readonly PrefabSpawner prefabSpawner;

        private readonly PixelStageData stageData;

        private readonly int width;
        private readonly int height;

        private readonly object[] fragments;

        static PixelStage()
        {
            // スポナー生成
            tileSpawner = (tilemap, tile, x, y) => tilemap.SetTile(new Vector3Int(x, y, 0), tile);
            prefabSpawner = (data, x, y, random, parent) =>
            {
                if (random.NextDouble() <= data.Probability)
                {
                    GameObject prefab = PrefabRegistry.Get(data.Name);

                    if (prefab != null)
                    {
                        GameObject gameObject = UnityEngine.Object.Instantiate(prefab, default, Quaternion.identity);

                        gameObject.transform.localPosition = new(x + 0.5F, y + 0.5F, 0F);
                        gameObject.transform.localEulerAngles = Quaternion.Euler(0F, 0F, data.Angle).eulerAngles;
                        gameObject.transform.localScale = new(data.Scale, data.Scale);
                        gameObject.transform.SetParent(parent.transform);
                    }
                }
            };
        }

        public PixelStage(Sprite stageSource, string stageData) : this(stageSource, JsonUtility.FromJson<PixelStageData>(stageData)) { }

        public PixelStage(Sprite stageSource, PixelStageData stageData)
        {
            Dictionary<Color32, PixelObjectData> dataSet = new();

            this.stageData = stageData;

            // プレハブを登録する
            if (this.stageData != null && this.stageData.Objects != null)
            {
                foreach (PixelObjectData data in this.stageData.Objects)
                {
                    if (data != null)
                    {
                        PrefabRegistry.Get(data.Name);
                        dataSet[data.Source] = data;
                    }
                }
            }

            // オブジェクト生成
            if (stageSource != null)
            {
                Texture2D texture = stageSource.texture;

                width = IStage.WIDTH;
                height = stageSource.texture.height;

                fragments = new object[width * height];

                if (texture.isReadable)
                {
                    Color32[] pixels = texture.GetPixels32();
                    int sw = texture.width;
                    int rw = Mathf.Clamp(sw, 1, width);
                    int oi = width - rw; // 0 以上 width 未満

                    Color32 pixel;
                    int index;

                    for (int j = 0; j < height; ++j)
                    {
                        for (int i = 0; i < rw; ++i)
                        {
                            pixel = pixels[i + j * sw];
                            index = oi + i + j * width;

                            if (pixel.a == 0)
                                continue;

                            if (!dataSet.ContainsKey(pixel))
                            {
                                // タイル
                                string path = pixel.ToString();

                                // タイル登録
                                if (!TileRegistry.Has(path))
                                {
                                    TileRegistry.Set(path, Utils.CreateTile(16, 16, (texture, x, y, width, height) => pixel));
                                }

                                fragments[index] = TileRegistry.Get(path);
                            }
                            else
                            {
                                // GameObject
                                fragments[index] = dataSet[pixel];
                            }
                        }
                    }
                }
                else
                {
                    Debug.Log($"テクスチャの読み取りが許可されていないためステージを生成できませんでした…（ID: {this.stageData?.Id}）");
                }
            }
            else
            {
                width = IStage.WIDTH;
                height = 32;
                fragments = new TileSpawner[width * height];
            }
        }

        public string Id()
        {
            return stageData != null ? stageData.Id : "";
        }

        public int FirstWeight()
        {
            return stageData != null ? stageData.FirstWeight : 0;
        }

        public StageWeight[] Weights()
        {
            return stageData != null ? stageData.Weights : new StageWeight[0];
        }

        public StageObject Generate(Vector3 position, int seed)
        {
            GameObject stageObject = new(Id());

            GameObject gridObject = new("Grid");
            GameObject tilemapObject = new("Tilemap");

            Grid grid = gridObject.AddComponent<Grid>();
            Tilemap tilemap = tilemapObject.AddComponent<Tilemap>();
            TilemapRenderer renderer = tilemapObject.AddComponent<TilemapRenderer>();
            TilemapCollider2D tcol = tilemapObject.AddComponent<TilemapCollider2D>();
            CompositeCollider2D ccol = tilemapObject.AddComponent<CompositeCollider2D>();
            Rigidbody2D rb = tilemapObject.GetComponent<Rigidbody2D>();

            rb.bodyType = RigidbodyType2D.Static;

            // タイルとGameObjectを配置
            System.Random random = new(seed);

            object fragment;

            for (int j = 0; j < height; ++j)
            {
                for (int i = 0; i < width; ++i)
                {
                    fragment = fragments[i + j * width];

                    if (fragment is Tile tile)
                    {
                        tileSpawner.Invoke(tilemap, tile, i, j);
                    }
                    else if (fragment is PixelObjectData data)
                    {
                        prefabSpawner.Invoke(data, i, j, random, stageObject);
                    }
                }
            }

            stageObject.transform.localPosition = position + new Vector3(0F, -height * IStage.OFFSET);
            gridObject.transform.SetParent(stageObject.transform, false);
            tilemapObject.transform.SetParent(gridObject.transform, false);

            return new(this, stageObject, tilemap);
        }

        /// <summary>
        /// ピクセルステージ（インスペクタ用）
        /// </summary>
        [Serializable]
        public class PixelStageAsset
        {
            [Header("ステージ")]
            [SerializeField] private Sprite stage;

            [Header("定義ファイル（JSON形式）")]
            [SerializeField] private TextAsset definition;

            /// <summary>
            /// ピクセルステージを作成する
            /// </summary>
            /// <returns></returns>
            public PixelStage Create()
            {
                PixelStage pixelStage = null;

                if (stage != null && definition != null)
                {
                    pixelStage = new(stage, definition.text);
                }

                return pixelStage;
            }
        }

        /// <summary>
        /// 生成されるステージ
        /// </summary>
        [Serializable]
        public class PixelStageData
        {
            [Header("ID")]
            [SerializeField] private string id = "";

            [Header("最初に生成される確率")]
            [SerializeField] private int firstWeight;

            [Header("次に生成されるステージの確率")]
            [SerializeField] private StageWeight[] weights;

            [Header("オブジェクトデータ")]
            [SerializeField] private PixelObjectData[] objects;

            public PixelStageData(string id, int firstWeight, StageWeight[] weights, PixelObjectData[] objects)
            {
                this.id = id;
                this.firstWeight = firstWeight;
                this.weights = weights;
                this.objects = objects;
            }

            /// <summary>
            /// ID
            /// </summary>
            public string Id => id;

            /// <summary>
            /// 最初に生成される確率
            /// </summary>
            public int FirstWeight => firstWeight;

            /// <summary>
            /// 次に生成されるステージの確率
            /// </summary>
            public StageWeight[] Weights => weights;

            /// <summary>
            /// オブジェクトデータ
            /// </summary>
            public PixelObjectData[] Objects => objects;
        }

        /// <summary>
        /// 生成されるGameObject
        /// </summary>
        [Serializable]
        public class PixelObjectData
        {
            [Header("ソースカラー")]
            [SerializeField] private Color32 source;

            [Header("名前")]
            [SerializeField] private string name;

            [Header("角度")]
            [SerializeField] private float angle;

            [Header("大きさ")]
            [SerializeField] private float scale = 1F;

            [Header("生成確率")]
            [SerializeField] private double probability = 1D;

            public PixelObjectData(Color32 source, string name, float angle = 0F, float scale = 1F, double probability = 1D)
            {
                this.source = source;
                this.name = name;
                this.angle = angle;
                this.scale = scale;
                this.probability = probability;
            }

            /// <summary>
            /// ソースカラー
            /// </summary>
            public Color32 Source => source;

            /// <summary>
            /// 名前
            /// </summary>
            public string Name => name;

            /// <summary>
            /// 角度
            /// </summary>
            public float Angle => angle;

            /// <summary>
            /// 大きさ
            /// </summary>
            public float Scale => scale;

            /// <summary>
            /// 生成確率
            /// </summary>
            public double Probability => probability;
        }

        private delegate void TileSpawner(Tilemap tilemap, Tile tile, int x, int y);
        private delegate void PrefabSpawner(PixelObjectData data, int x, int y, System.Random random, GameObject parent);
    }
}
