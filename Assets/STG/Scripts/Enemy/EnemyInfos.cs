using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.STG.Enemy;

namespace Unity.STG.Enemy
{
    /// <summary>
    /// 敵の作成データ
    /// </summary>
    [CreateAssetMenu(menuName = "ScriptableObject/Data/EnemyInfos")]
    public class EnemyInfos : ScriptableObject
    {
        [System.Serializable]
        public struct CreateEnemyInfo
        {
            public string Id;
            public int createCount;
        }

        [System.Serializable]
        public struct SpawnEnemyInfo
        {
            public int level;
            public string ID;

            public float spawnPercentage;
            public int onceSpawnCount;

            public bool IsDefault()
            {
                return level == default(int) &&
                       ID == default(string) &&
                       spawnPercentage == default(float);
            }
        }

        [System.Serializable]
        public struct WaveInfo
        {
            public float FirstSpawnDelayTime;
            public int MaxSpawnCount;
            public float SpawnInterval; // スポーン間隔（秒）
            public List<SpawnEnemyInfo> enemies;
            public bool IsSpawnBossEnemy;
        }

        //ウェーブごとの敵の出現割合
        public List<WaveInfo> WaveEnemyList;

        //作成する敵のリスト
        public List<CreateEnemyInfo> CreateEnemyList;

        public GameObject BossEnemyPrefab;
    }
}
