using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using Unity.STG.Game;

namespace Unity.STG.Props {
    public class GroundGenerater : MonoBehaviour
    {
        [System.Serializable]
        public struct GenerateInfo
        {
            public Swamp swamp;
            public float MaxGenerationThreshold; // ノイズ値の生成閾値
        }

        public struct GenerateSize 
        {
            public Vector2 TopLeft;
            public Vector2 BottomRight;
            public GenerateSize(Vector2 topLeft, Vector2 bottomRight)
            {
                TopLeft = topLeft;
                BottomRight = bottomRight;
            }

            // 他の四角形との当たり判定
            public bool Intersects(GenerateSize other)
            {
                // 当たり判定条件
                return TopLeft.x <= other.BottomRight.x && BottomRight.x >= other.TopLeft.x &&
                       TopLeft.y >= other.BottomRight.y && BottomRight.y <= other.TopLeft.y;
            }
        }

        //threshold 0.67
        [SerializeField] private Vector3 GenerateStartPosition = new Vector3();//生成初期位置
        [SerializeField] private int width = 10;        // 横のサイズ
        [SerializeField] private int height = 10;       // 縦のサイズ
        [SerializeField] private float scale = 1.0f;    // ノイズのスケール
        [SerializeField] private List<GenerateInfo> GenerateInfos; //生成リスト
        [SerializeField] private Vector2 TileSize = new Vector2(); //タイルの大きさ

        private const float GenerateLength = 11.0f;
        private float seed = 1.0f;
        private bool m_IsActive = false;
        private Vector3 m_GenerateStartPosition;
        private float m_CurrentGenerateLength;
        private float m_CurrentGenerateRatio;

        public void SetActiveGenerate(bool isActive)
        {
            if (isActive) 
            {
                Generate();
                m_CurrentGenerateLength = GenerateLength;
            } 

            m_IsActive = isActive;
        }
        public void SetGenerateRatio(float ratio)
        {
            m_CurrentGenerateRatio = ratio;
        }


        // Update is called once per frame
        void Update()
        {
            if (!m_IsActive) return;

            m_CurrentGenerateLength -= -GameDirector.Instance.CurrentStageScrollVelocity.y * Time.deltaTime;
            if (m_CurrentGenerateLength < 0.0f)
            {
                m_CurrentGenerateLength = GenerateLength;
                Generate();
            }
        }

        void Generate()
        {
            //シード値設定
            seed = Random.Range(0f, 100f);

            var otherSwampSizes = new List<GenerateSize>();

            for (int x = 1; x < width-1; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    //他の生成物と重なる可能性がある座標はスキップ
                    var size = new GenerateSize(new Vector2(x, y) + new Vector2(-2, 2), new Vector2(x, y) - new Vector2(-2, 2));
                    
                    if (IsIntersectSwamp(otherSwampSizes, size)) continue;

                    // パーリンノイズの値を取得して、生成物を決定する
                    var swamp = GenerateSwamp(Mathf.PerlinNoise(x * scale + seed, y * scale + seed));

                    //生成しない場合sa
                    if (!swamp) continue;

                    //生成
                    Vector3 position = GenerateStartPosition + new Vector3(x * TileSize.x, y * TileSize.y, 0);
                    Instantiate(swamp, position,Quaternion.identity);
                    otherSwampSizes.Add(size);
                }
            }
        }

        //画面外の毒沼を削除し、画面内の毒沼はダメージ無効にする
        public void DisableDamageSwampOnOutOfGameScreenn()
        {
            var swamps = FindObjectsOfType<Swamp>();
            var range = GameDirector.Instance.m_MoveRange;

            for (int i = swamps.Length - 1; i >= 0; i--)
            {
                Vector2 position = (Vector2)swamps[i].transform.position;

                //画面外なら削除
                if (position.x > range.x ||
                    position.x < -range.x ||
                    position.y > range.y ||
                    position.y < -range.y
                )
                {
                    Destroy(swamps[i].gameObject);
                }
                else　//画面内なら削除せずに無効化
                {
                    swamps[i].DisableDamage();
                }
            }
        }

        //全てのゲーム内の毒沼を削除する
        public void DestoryAllSwamp()
        {
            var swamps = FindObjectsOfType<Swamp>();

            for (int i = swamps.Length - 1; i >= 0; i--)
            {
                Destroy(swamps[i].gameObject);
            }
        }

        bool IsIntersectSwamp(List<GenerateSize> otherSwampSizes, GenerateSize generateSize)
        {
            foreach (var other in otherSwampSizes)
            {
                if (other.Intersects(generateSize))
                {
                    return true;
                }
            }

            return false;
        }

        Swamp GenerateSwamp(float noiseValue)
        {
            foreach (var GenerateInfo in GenerateInfos)
            {
                if (noiseValue >= GenerateInfo.MaxGenerationThreshold * m_CurrentGenerateRatio)
                {
                    return GenerateInfo.swamp;
                }

            }

            return null;
        }
    }
}
