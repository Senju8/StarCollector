using System;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UIElements;

namespace Stage
{
    /// <summary>
    /// 生成されたステージのコンテキスト
    /// </summary>
    public class StageObject
    {
        private readonly IStage stage;
        private readonly GameObject gameObject;
        private readonly Tilemap tilemap;

        /// <summary>
        /// ステージ
        /// </summary>
        public IStage Stage => stage;

        /// <summary>
        /// GameObject
        /// </summary>
        public GameObject GameObject => gameObject;

        /// <summary>
        /// タイルマップ
        /// </summary>
        public Tilemap Tilemap => tilemap;

        /// <summary>
        /// ステージの範囲（最小X、最大X）
        /// </summary>
        public Vector2 Area
        {
            get
            {
                Vector2 area = new(-IStage.WIDTH * IStage.OFFSET, IStage.WIDTH * (1F - IStage.OFFSET));

                if (gameObject != null)
                {
                    float position = gameObject.transform.position.x;

                    area += new Vector2(position, position);
                }

                return area;
            }
        }

        public StageObject(IStage stage, GameObject gameObject, Tilemap tilemap)
        {
            this.stage = stage;
            this.gameObject = gameObject;
            this.tilemap = tilemap;
        }

        public override int GetHashCode()
        {
            return gameObject != null ? gameObject.GetHashCode() : base.GetHashCode();
        }

        public override bool Equals(object obj)
        {
            return gameObject != null ? gameObject.Equals(obj) : base.Equals(obj);
        }

        /// <summary>
        /// StageObjectを破壊する
        /// </summary>
        public void Destory()
        {
            if (gameObject != null)
            {
                UnityEngine.Object.Destroy(gameObject);
            }
        }

        /// <summary>
        /// 次に生成されるステージ選択する
        /// </summary>
        /// <param name="seed"></param>
        /// <returns></returns>
        public string Choose(int seed)
        {
            return stage != null ? IStage.ChooseStage(stage.Weights(), seed) : "";
        }

        /// <summary>
        /// タイルの取得、適用をする
        /// </summary>
        public void Apply(Rect area, Accesor accessor)
        {
            if (accessor == null)
                return;

            Vector2 offset = gameObject != null ? gameObject.transform.position : default;

            int i0 = (int)Math.Floor(area.xMin - offset.x);
            int i1 = (int)Math.Floor(area.xMax - offset.x);
            int j0 = (int)Math.Floor(area.yMin - offset.y);
            int j1 = (int)Math.Floor(area.yMax - offset.y);

            int w = i1 - i0 + 1;
            int h = j1 - j0 + 1;

            TileBase[] tiles = new TileBase[Math.Max(0, w * h)];

            // タイル取得
            for (int j = j0; j <= j1; ++j)
            {
                for (int i = i0; i <= i1; ++i)
                {
                    tiles[i - i0 + (j - j0) * w] = accessor.Invoke(tilemap, new(i, j, 0));
                }
            }

            // タイル適用
            for (int j = j0; j <= j1; ++j)
            {
                for (int i = i0; i <= i1; ++i)
                {
                    tilemap.SetTile(new(i, j, 0), tiles[i - i0 + (j - j0) * w]);
                }
            }
        }

        public delegate TileBase Accesor(Tilemap tilemap, Vector3Int position);
    }
}
