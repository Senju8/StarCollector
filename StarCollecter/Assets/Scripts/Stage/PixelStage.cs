using Registry;
using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;
using Util;
using static Unity.VisualScripting.Member;

namespace Stage
{
    /// <summary>
    /// ピクセルステージ
    /// </summary>
    public class PixelStage : IStage
    {
        private readonly PixelStageData stageData;

        private readonly PixelObjectData[] dataSet;
        private readonly Tile[] tiles;

        private readonly int width;
        private readonly int height;

        public PixelStage(Sprite stageSource, string stageData) : this(stageSource, JsonUtility.FromJson<PixelStageData>(stageData)) { }

        public PixelStage(Sprite stageSource, PixelStageData stageData)
        {
            this.stageData = stageData;

            // ステージ初期化
            if (stageSource != null)
            {
                Texture2D texture = stageSource.texture;

                width = IStage.WIDTH;
                height = stageSource.texture.height;

                tiles = new Tile[width * height];

                int sw = texture.width;
                int rw = Mathf.Clamp(sw, 1, width);
                int oi = width - rw; // 0 以上 width 未満

                // プレハブを登録する
                List<PixelObjectData> dataList = new();

                if (this.stageData != null && this.stageData.Objects != null)
                {
                    foreach (PixelObjectData data in this.stageData.Objects)
                    {
                        if (data != null)
                        {
                            PrefabRegistry.Load(data.Name);

                            if (PrefabRegistry.Has(data.Name))
                            {
                                dataList.Add(data);
                            }
                        }
                    }
                }

                // オブジェクトデータ初期化
                dataSet = dataList.ToArray();

                // タイル初期化
                if (texture.isReadable)
                {
                    Color32[] pixels = texture.GetPixels32();
                    Color32 pixel;

                    for (int j = 0; j < height; ++j)
                    {
                        for (int i = 0; i < rw; ++i)
                        {
                            pixel = pixels[i + j * sw];

                            if (pixel.a == 0)
                                continue;

                            string path = pixel.ToString();

                            // タイル登録
                            if (!TileRegistry.Has(path))
                            {
                                TileRegistry.Set(path, Utils.CreateTile(16, 16, (texture, x, y, width, height) => pixel));
                            }

                            tiles[oi + i + j * width] = TileRegistry.Get(path);
                        }
                    }
                }
                else
                {
                    Debug.Log($"テクスチャの読み取りが許可されていないため地形を生成できませんでした…（ID: {this.stageData?.Id}）");
                }
            }
            else
            {
                width = IStage.WIDTH;
                height = 32;
                tiles = new Tile[width * height];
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

            Tile tile;

            if (tiles != null)
            {
                for (int j = 0; j < height; ++j)
                {
                    for (int i = 0; i < width; ++i)
                    {
                        tile = tiles[i + j * width];

                        if (tile != null)
                        {
                            tilemap.SetTile(new Vector3Int(i, j, 0), tile);
                        }
                    }
                }
            }

            if (dataSet != null)
            {
                foreach (PixelObjectData data in dataSet)
                {
                    if (data != null && random.NextDouble() <= data.Probability)
                    {
                        GameObject prefab = PrefabRegistry.Get(data.Name);

                        if (prefab != null)
                        {
                            GameObject gameObject = UnityEngine.Object.Instantiate(prefab, default, Quaternion.identity);

                            gameObject.transform.localPosition = new(data.Position.x + 0.5F, data.Position.y + 0.5F, 0F);
                            gameObject.transform.localEulerAngles = Quaternion.Euler(0F, 0F, data.Rotation).eulerAngles;
                            gameObject.transform.localScale = new(data.Scale, data.Scale);
                            gameObject.transform.SetParent(stageObject.transform);
                        }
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
            [Header("名前")]
            [SerializeField] private string name;

            [Header("位置")]
            [SerializeField] private Vector2Int position;

            [Header("角度")]
            [SerializeField] private float rotation;

            [Header("大きさ")]
            [SerializeField] private float scale = 1F;

            [Header("生成確率")]
            [SerializeField] private double probability = 1D;

            public PixelObjectData(string name, Vector2Int position, float rotation = 0F, float scale = 1F, double probability = 1D)
            {
                this.name = name;
                this.rotation = rotation;
                this.scale = scale;
                this.probability = probability;
            }

            /// <summary>
            /// 名前
            /// </summary>
            public string Name => name;

            /// <summary>
            /// 位置
            /// </summary>
            public Vector2Int Position => position;

            /// <summary>
            /// 角度
            /// </summary>
            public float Rotation => rotation;

            /// <summary>
            /// 大きさ
            /// </summary>
            public float Scale => scale;

            /// <summary>
            /// 生成確率
            /// </summary>
            public double Probability => probability;
        }
    }
}
