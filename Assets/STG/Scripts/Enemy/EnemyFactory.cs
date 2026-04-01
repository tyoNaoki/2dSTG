using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Assertions;
using Unity.STG.Enemy;
using Unity.STG.Game;
using Unity.STG.Item;
using UnityEngine.UI;
using App.BaseSystem.DataStores.ScriptableObjects.Status;

namespace Unity.STG.Enemy
{
    public class BaseNormalEnemyFactory : ActorFactory
    {
        private EnemyManager m_EnemyManager;
        private StatusData m_EnemyData;

        public BaseNormalEnemyFactory(EnemyManager enemyManager,StatusData enemyData)
        {
            m_EnemyManager = enemyManager;
            m_EnemyData = enemyData;
        }

        public override GameObject CreateObject(GameObject prefab)
        {
            GameObject instance = GameObject.Instantiate(prefab);

            if (instance == null)
            {
                Debug.LogError("Actor component is missing from the prefab.");
                return null;
            }

            instance.GetComponent<SpriteRenderer>().sprite = m_EnemyData.sprite;
            instance.transform.localScale = m_EnemyData.spriteSize;
            var collider = instance.GetComponent<CircleCollider2D>();
            collider.radius = m_EnemyData.colliderSize;
            collider.offset = m_EnemyData.colliderOffset;
            instance.GetComponent<Animator>().runtimeAnimatorController = m_EnemyData.animController;

            var health = instance.GetComponent<Health>();
            health.OnDie += m_EnemyManager.OnDeadNormalEnemy;

            var image = instance.GetComponentInChildren<Image>();
            image.rectTransform.position = m_EnemyData.healthBarOffset;
            image.rectTransform.sizeDelta = m_EnemyData.healthBarSize;

            var movement = CreateMovementType();

            if (movement != null)
            {
                instance.AddComponent(movement);
            } 

            return instance;
        }

        protected virtual System.Type CreateMovementType() { return null; }
    }
    
    //ˆÈ‰º“®‚«‚â‹@”\‚ª‚ ‚é‚²‚Æ‚É’Ç‰Á
    public class StraightEnemyFactory : BaseNormalEnemyFactory
    {
        public StraightEnemyFactory(EnemyManager enemyManager, StatusData statusData)
        : base(enemyManager, statusData) { }

        protected override System.Type CreateMovementType()
        {
            return typeof(EnemyStraightMovement);
        }
    }

    public class FollowPlayerEnemyFactory : BaseNormalEnemyFactory
    {
        public FollowPlayerEnemyFactory(EnemyManager enemyManager, StatusData statusData)
        : base(enemyManager, statusData) { }

        protected override System.Type CreateMovementType()
        {
            return typeof(EnemyFollowPlayerMovement);
        }
    }
    public class ChargeEnemyFactory : BaseNormalEnemyFactory
    {
        public ChargeEnemyFactory(EnemyManager enemyManager, StatusData statusData)
        : base(enemyManager, statusData) { }

        protected override System.Type CreateMovementType()
        {
            return typeof(EnemyChargeMovement);
        }
    }
}
