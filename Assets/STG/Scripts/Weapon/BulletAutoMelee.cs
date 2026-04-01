using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using App.BaseSystem.DataStores.ScriptableObjects.Status;

namespace Unity.STG.Weapon
{
    public enum AutoMeleeType
    { 
        Detect,
        Auto
    }

    public class BulletAutoMelee : BulletBase
    {

        BulletBase m_BulletBase;

        CircleCollider2D m_Collider;

        protected override void Awake()
        {
            base.Awake();
            m_BulletBase = GetComponent<BulletBase>();

            m_BulletBase.OnInitialize += OnInitialize;
        }

        new void OnInitialize(WeaponController controller,BulletStatus status)
        {
            m_Collider = GetComponent<CircleCollider2D>();

            if (status is not AutoMeleeBulletStatus) {
                OnRelease();
                return;
            }

            var melee = status as AutoMeleeBulletStatus;
            if (melee.MeleeType == AutoMeleeType.Detect)
            {
                Transform target = DetectRandomEnemy(controller.m_DetectionEnemies);
                if (!target)
                {
                    OnRelease();
                    return;
                }

                transform.position = target.position;
                transform.rotation = Quaternion.Euler(0, 0, m_BulletBase.m_CorrectRotation);
            }

            SetSize(melee.BulletScale);
            SetColliderActive(true);
        }

        void OnRelease()
        {
            SetColliderActive(false);
            m_BulletBase.Release();
        }

        void SetSize(Vector3 colliderSize)
        {
            //m_Collider.size = colliderSize;
            gameObject.transform.localScale = colliderSize;
        }

        void SetColliderActive(bool IsEnable)
        {
            m_Collider.enabled = IsEnable;
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (CanTakeDamage(collision.gameObject))
            {
            }
        }

        Transform DetectRandomEnemy(Collider2D[]detectEnemies)
        {
            if (detectEnemies.Length <= 0) return null;

            Collider2D[] enemies = detectEnemies;

            // アクティブな敵の中からランダムに1つを選択
            Collider2D randomEnemy = enemies[Random.Range(0, enemies.Length)];
            return randomEnemy.transform;
        }
    }
}
