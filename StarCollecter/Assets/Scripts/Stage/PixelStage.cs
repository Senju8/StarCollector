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
        private static readonly Color32 black = new(0, 0, 0, 255);
        private static readonly Tile stageTile;

        private readonly PixelStageData stageData;

        private readonly Color32[] pixels;
        private readonly int width;
        private readonly int height;

        private readonly Dictionary<Color32, PixelObjectData> objects = new();

        static PixelStage()
        {
            // マップタイル生成
            stageTile = Utils.CreateTile(16, 16, (texture, x, y, width, height) => Utils.Black);
        }

        public PixelStage(Sprite stageSource, string stageData) : this(stageSource, JsonUtility.FromJson<PixelStageData>(stageData)) { }

        public PixelStage(Sprite stageSource, PixelStageData stageData)
        {
            this.stageData = stageData;

            // ステージ情報初期化
            if (stageSource != null)
            {
                width = IStage.WIDTH;
                height = stageSource.texture.height;
                pixels = new Color32[width * height];

                // ピクセルをコピー
                Texture2D texture = stageSource.texture;
                Color32[] src = texture.GetPixels32();
                int sw = texture.width;
                int rw = Mathf.Clamp(sw, 1, width);
                int oi = width - rw; // 0 以上 width 未満

                for (int j = 0; j < height; ++j)
                {
                    for (int i = 0; i < rw; ++i)
                    {
                        pixels[oi + i + j * width] = src[i + j * sw];
                    }
                }
            }
            else
            {
                width = IStage.WIDTH;
                height = 32;
                pixels = new Color32[width * height];
            }

            // プレハブを登録する
            if (this.stageData != null && this.stageData.Objects != null)
            {
                foreach (PixelObjectData objectData in this.stageData.Objects)
                {
                    if (objectData != null)
                    {
                        PrefabRegistry.Get(objectData.Name);
                        objects[objectData.Source] = objectData;
                    }
                }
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

            Grid grid = gridObject.GetOrAddComponent<Grid>();
            Tilemap tilemap = tilemapObject.GetOrAddComponent<Tilemap>();
            TilemapRenderer renderer = tilemapObject.GetOrAddComponent<TilemapRenderer>();
            TilemapCollider2D tcol = tilemapObject.GetOrAddComponent<TilemapCollider2D>();
            CompositeCollider2D ccol = tilemapObject.GetOrAddComponent<CompositeCollider2D>();
            Rigidbody2D rb = tilemapObject.GetOrAddComponent<Rigidbody2D>();

            stageObject.transform.position = position + new Vector3(0F, -height * IStage.OFFSET);
            gridObject.transform.SetParent(stageObject.transform, false);
            tilemapObject.transform.SetParent(gridObject.transform, false);

            rb.bodyType = RigidbodyType2D.Static;

            // タイルとGameObjectを配置
            Color32 pixel;
            for (int j = 0; j < height; ++j)
            {
                for (int i = 0; i < width; ++i)
                {
                    pixel = pixels[i + width * j];

                    if (pixel.Equals(black))
                    {
                        // タイル
                        tilemap.SetTile(new Vector3Int(i, j, 0), stageTile);
                    }
                    else
                    {
                        // GameObject
                        if (objects.ContainsKey(pixel))
                        {
                            PixelObjectData obj = objects[pixel];
                            GameObject prefab = PrefabRegistry.Get(obj.Name);

                            if (prefab != null)
                            {
                                GameObject gameObject = UnityEngine.Object.Instantiate(prefab, new(i + 0.5F, j + 0.5F, 0F), Quaternion.Euler(0F, 0F, obj.Angle));

                                gameObject.transform.localScale = new(obj.Scale, obj.Scale);
                                gameObject.transform.SetParent(stageObject.transform);
                            }
                        }
                    }
                }
            }

            return new(this, stageObject, tilemap);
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
            [Header("ソース")]
            [SerializeField] private Color32 source;

            [Header("名前")]
            [SerializeField] private string name;

            [Header("角度")]
            [SerializeField] private float angle;

            [Header("大きさ")]
            [SerializeField] private float scale = 1F;

            public PixelObjectData(Color32 source, string name, float angle, float scale)
            {
                this.source = source;
                this.name = name;
                this.angle = angle;
                this.scale = scale;
            }

            /// <summary>
            /// ソース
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
        }
    }
}
