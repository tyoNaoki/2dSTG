using UnityEngine;
using Unity.STG.Game;
using App.BaseSystem.DataStores.ScriptableObjects.Status;

namespace Unity.STG.Weapon
{
    public class BulletBossExplosion : BulletBase
    {
        public float m_StartExplosionTime { get; set; }
        public float m_ExplosionTime { get; set; }
        public float m_ExplosionRadius { get; set; }

        private bool m_IsExplosion;
        private float m_Timer;
        private BulletBase m_BulletBase;
        private CircleCollider2D m_Collider;

        protected override void Awake()
        {
            base.Awake();

            m_BulletBase = GetComponent<BulletBase>();

            m_BulletBase.OnInitialize += OnInitialize;
        }

        new void OnInitialize(WeaponController controller, BulletStatus status)
        {
            Vector2 moveRange = GameDirector.Instance.m_MoveRange;
            transform.position = new Vector3(Random.Range(-moveRange.x, moveRange.x), Random.Range(-moveRange.y, moveRange.y), 0);

            var bulletStatus = status as BossExplosionBulletStatus;

            m_Velocity = new Vector3();
            m_Timer = bulletStatus.StartExplosionTime;
            m_Animator.speed = 1.0f / m_Timer;
            m_ExplosionRadius = bulletStatus.ExplosionRadius;
            m_ExplosionTime = bulletStatus.ExplosionTime;

            m_Collider = GetComponent<CircleCollider2D>();
            if (m_Collider) m_Collider.enabled = false;

            m_IsExplosion = false;
        }

        void Update()
        {
            if (!Owner||m_IsExplosion) return;

            if (m_Timer > 0.0f)
            {
                m_Timer -= Time.deltaTime;

                return;
            }

            StartExplosion();
        }
        
        void StartExplosion()
        {
            if (m_Collider) m_Collider.enabled = true;

            Explosion();
        }

        private void OnTriggerEnter2D(Collider2D collider)
        {
            if (!m_IsExplosion) return;

            if (CanTakeDamage(collider.gameObject)) { }
        }

        public void Explosion()
        {
            m_IsExplosion = true;

            CancelInvoke("Release");
            m_Animator.SetTrigger("Explosion");
            AudioManager.Instance.PlaySound("BossExplosion",transform.position,1.0f);
            m_Animator.speed = 1.0f / m_ExplosionTime;
            transform.localScale = new Vector3(m_ExplosionRadius, m_ExplosionRadius, 1);
        }
    }
}
