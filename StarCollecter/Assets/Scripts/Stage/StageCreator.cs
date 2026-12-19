using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Stage
{
    /// <summary>
    /// ステージクリエイタ
    /// </summary>
    public static class StageCreator
    {
        public const int PIXELS = 16;

        /// <summary>
        /// ステージソース（画像）とステージデータ（JSON形式）からステージ（IStage）を生成する
        /// </summary>
        /// <param name="stageSource"></param>
        /// <param name="objectData"></param>
        /// <returns></returns>
        public static SpriteStage Create(Sprite stageSource, string stageData)
        {
            return new(stageSource, stageData);
        }

        public class SpriteStage : IStage
        {
            private static readonly PrefabRegistry prefabs = new();

            private static readonly Color32 black = new(0, 0, 0, 255);
            private static readonly Tile stageTile;

            private readonly StageData data;

            private readonly Color32[] pixels;
            private readonly int width;
            private readonly int height;

            private readonly Dictionary<Color32, ObjectData> objects = new();

            public static Sprite Square(int width, int height, Color32 color)
            {
                Texture2D texture = new(width, height);
                Color32[] pixels = new Color32[width * height];

                int length = pixels.Length;
                for (int i = 0; i < length; ++i)
                {
                    pixels[i] = color;
                }

                texture.SetPixels32(pixels);

                return Sprite.Create(
                    texture,
                    new(0, 0, width, height),
                    new(0.5F, 0.5F),
                    PIXELS);
            }

            static SpriteStage()
            {
                // マップタイル生成
                stageTile = ScriptableObject.CreateInstance<Tile>();
                stageTile.sprite = Square(16, 16, Color.black);
            }

            public SpriteStage(Sprite stageSource, string stageData)
            {
                // ステージソース初期化
                if (stageSource != null)
                {
                    width = stageSource.texture.width;
                    height = stageSource.texture.height;
                    pixels = stageSource.texture.GetPixels32();
                }
                else
                {
                    width = 32;
                    height = 32;
                    pixels = new Color32[width * height];
                }

                // プレハブを登録する
                try
                {
                    data = JsonUtility.FromJson<StageData>(stageData);

                    if (data != null && data.Objects != null)
                    {
                        foreach (ObjectData obj in data.Objects)
                        {
                            if (obj != null)
                            {
                                prefabs.Load(obj.Name);
                                objects[obj.Source] = obj;
                            }
                        }
                    }
                }
                catch
                {
                    Debug.Log("ステージソースの読み込みに失敗しました…");
                }
            }

            public string Id()
            {
                return data != null ? data.Id : "";
            }

            public float Width()
            {
                return width;
            }

            public int FirstWeight()
            {
                return data != null ? data.FirstWeight : 0;
            }

            public StageWeight[] Weights()
            {
                return data != null ? data.Weights : new StageWeight[0];
            }

            public GameObject Generate(Vector3 position, int seed)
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

                stageObject.transform.position = position + new Vector3(0F, -height / 2F);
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
                                ObjectData obj = objects[pixel];
                                GameObject prefab = prefabs[obj.Name];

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

                return stageObject;
            }

            /// <summary>
            /// 生成されるステージ
            /// </summary>
            [Serializable]
            public class StageData
            {
                [Header("ID")]
                [SerializeField] private string id = "";

                [Header("最初に生成される確率")]
                [SerializeField] private int firstWeight;

                [Header("次に生成されるステージの確率")]
                [SerializeField] private StageWeight[] weights;

                [Header("オブジェクトデータ")]
                [SerializeField] private ObjectData[] objects;

                public StageData(string id, int firstWeight, StageWeight[] weights, ObjectData[] objects)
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
                public ObjectData[] Objects => objects;
            }

            /// <summary>
            /// 生成されるGameObject
            /// </summary>
            [Serializable]
            public class ObjectData
            {
                [Header("ソース")]
                [SerializeField] private Color32 source;

                [Header("名前")]
                [SerializeField] private string name;

                [Header("角度")]
                [SerializeField] private float angle;

                [Header("大きさ")]
                [SerializeField] private float scale = 1F;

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

            /// <summary>
            /// プレハブレジストリ
            /// </summary>
            private class PrefabRegistry
            {
                public const string PREFAB_LOCATION = "Prefabs/Object";

                private readonly Dictionary<string, GameObject> prefabs = new();

                public GameObject this[string name]
                {
                    get
                    {
                        GameObject prefab = null;

                        if (prefabs.ContainsKey(name))
                        {
                            prefab = prefabs[name];
                        }

                        return prefab;
                    }

                    set
                    {
                        if (!string.IsNullOrEmpty(name))
                        {
                            if (value != null)
                            {
                                prefabs[name] = value;
                            }
                            else
                            {
                                prefabs.Remove(name);
                            }
                        }
                    }
                }

                /// <summary>
                /// アセットからプレハブをロードしてレジストリに登録する
                /// </summary>
                /// <param name="name"></param>
                public void Load(string name)
                {
                    if (!string.IsNullOrEmpty(name) && !prefabs.ContainsKey(name))
                    {
                        this[name] = Resources.Load<GameObject>($"{PREFAB_LOCATION}/{name}");
                    }
                }
            }
        }
    }
}
