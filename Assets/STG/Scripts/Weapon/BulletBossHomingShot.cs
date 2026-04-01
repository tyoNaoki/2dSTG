using UnityEngine;
using Unity.STG.Game;
using Unity.STG.Player;
using App.BaseSystem.DataStores.ScriptableObjects.Status;

namespace Unity.STG.Weapon
{
    public class BulletBossHomingShot : BulletBase
    {
        private float m_MaxLife;
        private BulletBase m_BulletBase;
        private CircleCollider2D m_Collider;
        private bool m_IsDestroy = false;

        protected override void Awake()
        {
            base.Awake();

            m_BulletBase = GetComponent<BulletBase>();

            m_BulletBase.OnInitialize += OnInitialize;
        }

        new void OnInitialize(WeaponController controller, BulletStatus status)
        {
            m_Velocity = new Vector3();
            m_IsDestroy = false;
            m_MaxLife = status.MaxLifeTime;

            Invoke("Release",m_MaxLife);
        }

        void Update()
        {
            if (!Owner||m_IsDestroy) return;

            transform.position += CalcMoveposition();
        }

        private Vector3 CalcMoveposition()
        {
            Vector3 temp = (PlayerController.m_Player.transform.position - transform.position);
            Vector3 direction = temp / temp.magnitude;
            return m_BulletSpeed * direction * Time.deltaTime;
        }

        private void OnTriggerEnter2D(Collider2D collider)
        {
            if (m_IsDestroy) return;

            if (CanTakeDamage(collider.gameObject))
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
}
