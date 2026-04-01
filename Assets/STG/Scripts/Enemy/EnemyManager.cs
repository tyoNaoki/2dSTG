using System.Collections;
using System.Collections.Generic;
using App.BaseSystem.DataStores.ScriptableObjects.Status;
using UnityEngine;
using Unity.STG.Game;
using System.Linq;
using Unity.STG.Item;

namespace Unity.STG.Enemy
{
    public class EnemyManager : MonoBehaviour
    {
        private float m_TimeToNextBreakTime = 0.0f;

        private EnemySpawner m_Spawner;
        private DropItemSpawner m_DropItemSpawner;

        private bool m_CanSpawnEnemy;
        private bool m_IsSpawnBossEnemyOnRound;

        // Start is called before the first frame update
        void Awake()
        {
            m_DropItemSpawner = GetComponent<DropItemSpawner>();
            m_Spawner = GetComponent<EnemySpawner>();
            m_Spawner.CreateEnemy(GetComponent<ActorManager>(), this);
            m_CanSpawnEnemy = false;
        }

        // Update is called once per frame
        void Update()
        {
            if (m_CanSpawnEnemy)
            {
                m_Spawner.SpawnEnemies();
            }
        }

        public void StartSpawnEnemies(int round)
        {
            if (m_Spawner.GetWaveCount()<= round) return;

            m_Spawner.SetUpSpawnEnemies(round);

            //ボス出現ラウンドかどうか
            if (m_Spawner.IsSpawnBossWave(round))
            {
                SpawnBossEnemy();
            }

            m_CanSpawnEnemy = true;
        }

        public void FinishSpawnEnemies()
        {
            m_CanSpawnEnemy = false;
            m_Spawner.FinishSpawnEnemies();
        }

        public void SpawnBossEnemy()
        {
            var boss = m_Spawner.SpawnBossEnemy();

            if (!boss) return;

            boss.GetComponent<Health>().OnDie += OnDeadBossEnemy;
        }

        public void OnDeadNormalEnemy(GameObject gameObject)
        {
            var enemy = gameObject.GetComponent<EnemyController>();
            var position = gameObject.transform.position;
            int coinExp = enemy.CoinExp;

            //大きいコインドロップ
            int bigCoinNum = coinExp / 50;
            m_DropItemSpawner.SpawnDropItem(bigCoinNum, DropItemCategory.BigCoin, position);

            //通常コインドロップ
            int coinNum = (coinExp % 50) / 10;
            m_DropItemSpawner.SpawnDropItem(coinNum, DropItemCategory.Coin, position);
        }

        public void OnDeadBossEnemy(GameObject gameObject)
        {
            Debug.Log("Boss is Dead");
            GameDirector.Instance.GameClear();
        }

        public bool IsBossRound(int round)
        {
            return m_Spawner.IsSpawnBossWave(round);
        }

        public int GetWaveCount()
        {
            return m_Spawner.GetWaveCount();
        }
    }
}
