using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.STG.Game;
using App.BaseSystem.DataStores.ScriptableObjects.Status;
using System.Linq;

namespace Unity.STG.Enemy
{
    public class EnemySpawner : MonoBehaviour
    {
        [SerializeField]EnemyInfos m_EnemyInfos;
        [SerializeField] GameObject m_NormalEnemyPrefab;

        [Header("BossSpawnInfo")]
        public Vector3 BossSpawnPosition;
        public Vector3 BossSpawnRotation;

        private float m_CurrentSpawnDelayTime = 0.0f;
        public float m_SpawnTime { get; set; }

        private StatusDataStore m_EnemyData;

        private int m_CurrentWaveIndex;
        private ActorManager m_ActorManager; // ActorManagerへの参照

        private float m_SpawnPositionRange = 8.5f;
        private Vector3 m_SpawnPosition = new Vector3(0, 6, 0);
        private float m_TotalSpawnPercentage;

        private void Start()
        {
            m_SpawnTime = 0;
        }

        public void CreateEnemy(ActorManager actorManager,EnemyManager enemyManager)
        {
            m_ActorManager = actorManager;
            m_EnemyData = FindObjectOfType<StatusDataStore>();

            var CreateEnemyList = m_EnemyInfos.CreateEnemyList;

            for (int i = 0; i < CreateEnemyList.Count; i++)
            {
                if (string.IsNullOrEmpty(CreateEnemyList[i].Id)) continue;

                var data = m_EnemyData.FindWithId(CreateEnemyList[i].Id);

                bool result = m_ActorManager.CreateObjectPool(
                    data.Id,
                    m_NormalEnemyPrefab,
                    CreateEnemyFactory(data.EnemyType,enemyManager,data),
                    CreateEnemyList[i].createCount
                    );

                if (!result) Debug.LogError(CreateEnemyList[i].Id + " Create Falled");
            }
        }

        public void SpawnEnemy(string id,int level,StatusDataStore enemyData)
        {
            Vector2 moveRange = GameDirector.Instance.m_MoveRange;
            float xPosition = Random.Range(-moveRange.x, moveRange.x);

            //ステータスデータ検索
            var data = enemyData.FindWithId(id);

            //取得失敗
            if (data == null)
            {
                Debug.LogError(id + " get failed EnemyData!!");
                return;
            }

            //インスタンス取得
            Actor actor = m_ActorManager.Get(id);
            EnemyController enemy = actor.GetComponent<EnemyController>();

            //初期化
            bool result = enemy.OnInitialized(
                data,
                level,
                new Vector3(xPosition, m_SpawnPosition.y, m_SpawnPosition.z),
                Quaternion.Euler(new Vector3(0, 0, -180))
                );

            //失敗の場合、返す
            if (result == false) m_ActorManager.Release(id, actor);
        }

        public GameObject SpawnBossEnemy()
        {
            //ステータスデータ検索
            var data = m_EnemyData.FindWithId(m_EnemyInfos.BossEnemyPrefab.GetComponent<BossController>().ID);

            //取得失敗
            if (data == null) return null;

            var boss = Instantiate(m_EnemyInfos.BossEnemyPrefab, BossSpawnPosition, Quaternion.Euler(BossSpawnPosition));

            bool result = boss.GetComponent<BossController>().OnInitialized(data);

            if (result == false)
            {
                Destroy(boss);
                return null;
            }

            return boss;
        }

        public void FinishSpawnEnemies()
        {
            // シーン内のすべてのアクティブな敵を取得
            EnemyController[] activeEnemies = FindObjectsOfType<EnemyController>().Where(a => a.gameObject.activeInHierarchy).ToArray();
            foreach (EnemyController enemy in activeEnemies)
            {
                enemy.Release();
            }
        }

        public void SetUpSpawnEnemies(int index)
        {
            m_CurrentWaveIndex = index;
            m_TotalSpawnPercentage = CalculateTotalSpawnPercentage(index);
        }

        public bool IsSpawnBossWave(int round)
        {
            return m_EnemyInfos.WaveEnemyList[round].IsSpawnBossEnemy;
        }

        public void SpawnEnemies()
        {
            var wave = m_EnemyInfos.WaveEnemyList[m_CurrentWaveIndex];

            if (m_SpawnTime < Time.time)
            {
                for (int i = 0; i < wave.MaxSpawnCount; i++)
                {
                    int spawnIndex = CalcRandomEnemyIndex();

                    //どの敵も選ばれない、もしくは出現する敵がいない場合、時間だけ代入してスキップ
                    if (spawnIndex == -1)
                    {
                        continue;
                    }

                    var enemy = wave.enemies[spawnIndex];

                    for (int j = 0; j < enemy.onceSpawnCount; j++)
                    {
                        SpawnEnemy(enemy.ID, enemy.level, m_EnemyData);
                    }
                }

                m_SpawnTime = Time.time + wave.SpawnInterval;
            }
        }

        public int GetWaveCount()
        {
            return m_EnemyInfos.WaveEnemyList.Count;
        }

        public int CalcRandomEnemyIndex()
        {
            var m_CurrentEnemyList = m_EnemyInfos.WaveEnemyList[m_CurrentWaveIndex].enemies;
            if (m_CurrentEnemyList.Count == 0) return default;

            float randomPoint = Random.value * m_TotalSpawnPercentage;

            for (int i=0;i<m_CurrentEnemyList.Count;i++)
            {
                if (randomPoint < m_CurrentEnemyList[i].spawnPercentage)
                {
                    return i;
                }
                else
                {
                    randomPoint -= m_CurrentEnemyList[i].spawnPercentage;
                }
            }

            return -1;  // 万が一どの敵も選ばれなかった場合
        }

        private float CalculateTotalSpawnPercentage(int index)
        {
            var enemies = m_EnemyInfos.WaveEnemyList[index].enemies;
            float total = 0f;

            foreach (var enemy in enemies)
            {
                total += enemy.spawnPercentage;
            }

            return total;
        }

        private BaseNormalEnemyFactory CreateEnemyFactory(EnemyType enemyType,EnemyManager enemyManager,StatusData statusData)
        {
            switch (enemyType)
            {
                case EnemyType.FollowPlayerEnemy:
                    return new FollowPlayerEnemyFactory(enemyManager,statusData);
                case EnemyType.ChargeEnemy:
                    return new ChargeEnemyFactory(enemyManager,statusData);
                default:
                    return new BaseNormalEnemyFactory(enemyManager,statusData);
            }
        }
    }
}
