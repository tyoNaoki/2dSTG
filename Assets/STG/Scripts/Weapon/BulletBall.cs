using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.STG.Game;
using Unity.STG.Audio;
using Unity.STG.Utiles;
using App.BaseSystem.DataStores.ScriptableObjects.Status;

namespace Unity.STG.Weapon
{
    public enum BulletType
    {
        Normal,
        Penetration,
        Explosion
    }

    public class BulletBall : BulletBase{
        public float m_MaxLifeTime { get; set; }
        public float m_ExplosionTime { get; set; }
        public float m_ExplosionRadius { get; set; }

        BulletBase m_BulletBase;
        List<Collider> m_IgnoredColliders;
        public bool m_IsDestroy { get; private set; }
        private bool m_IsExplosion = false;

        private BulletType m_BulletType;

        private IBulletMovement bulletMovement;

        protected override void Awake()
        {
            base.Awake();
            m_BulletBase = GetComponent<BulletBase>();

            m_BulletBase.OnInitialize += OnInitialize;
        }

        new void OnInitialize(WeaponController weaponController,
            BulletStatus status)
        {
            m_BulletType = weaponController.CurrentBulletType;

            if (m_MoveType == BulletMoveType.Normal) 
            {
                m_Velocity = transform.up * m_BulletSpeed;
            }

            bulletMovement = GetComponent<IBulletMovement>();

            //パラメータ設定
            m_MaxLifeTime = status.MaxLifeTime;
            m_ExplosionRadius = status.ExplosionRadius;
            m_ExplosionTime = status.ExplosionTime;

            m_IsDestroy = false;
            m_IsExplosion = false;

            Invoke("Release", m_MaxLifeTime);
        }

        // Update is called once per frame
        void Update()
        {
            if (!Owner)
            {
                return;
            }

            transform.position += GameDirector.Instance.CurrentStageScrollVelocity * Time.deltaTime;

            if (m_IsExplosion) return;

            if (m_MoveType == BulletMoveType.Normal)
            {
                NormalBulletMovement();
            }
            else
            {
                bulletMovement?.Movement(transform, ref m_Velocity);
            }
        }

        private void OnTriggerEnter2D(Collider2D collider)
        {
            if (m_IsDestroy) return;

            if (CanTakeDamage(collider.gameObject)) {

                if (m_BulletType == BulletType.Explosion)
                {
                    Explosion();
                    
                    return;
                }

                if (m_BulletType != BulletType.Penetration)
                {
                    m_IsDestroy = true;

                    if (CheckIfTriggerExists(m_Animator, "Hit"))
                    {
                        m_Animator.SetTrigger("Hit");
                    }
                    else 
                    {
                        Release();
                    }

                    return;
                }
            }
        }

        public void NormalBulletMovement()
        {
            if (m_IsDestroy) return;

            Vector3 newPosition = transform.position + m_Velocity * Time.deltaTime;

            //画面外に出た場合、プールに返却
            if (newPosition.x > GameDirector.Instance.m_MoveRange.x ||
                newPosition.x < -GameDirector.Instance.m_MoveRange.x ||
                newPosition.y > GameDirector.Instance.m_MoveRange.y ||
                newPosition.y < -GameDirector.Instance.m_MoveRange.y
                )
            {
                Release();
                return;
            }

            transform.position = newPosition;
        }

        public void Explosion()
        {
            if (m_IsExplosion) return;
            m_IsExplosion = true;

            CancelInvoke("Release");
            m_Animator.SetTrigger("Explosion");

            OnPlaySound(BulletSoundType.Explosion);

            m_Animator.speed = 1.0f/m_ExplosionTime;
            transform.localScale = new Vector3(m_ExplosionRadius, m_ExplosionRadius, 1);
        }
    }
}
