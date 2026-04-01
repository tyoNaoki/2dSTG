using UnityEngine;
using Unity.STG.Game;
using Unity.STG.Utiles;
using App.BaseSystem.DataStores.ScriptableObjects.Status;

namespace Unity.STG.Weapon {

    /// <summary>
    /// Drop:ステージ内のランダムな場所で指定した時間後にその場で起爆、周囲の敵にダメージを与える
    public enum GrenadeType 
    {
        Drop
    }

    public class BulletGrenadeMovement : MonoBehaviour,IBulletMovement
    {
        private BulletBase m_BulletBase;
        public float m_StartExplosionTime{ get; set; }
        public GrenadeType m_GrenadeType{ get; set; }

        private bool m_IsExplosion;

        private float m_Timer;

        private CircleCollider2D m_Collider;

        void Awake()
        {
            m_BulletBase = GetComponent<BulletBase>();
    
            m_BulletBase.OnInitialize += OnInitialize;
        }
    
        void OnInitialize(WeaponController controller,BulletStatus status)
        {
            bool haveMovement = false;
            foreach (var movement in status.MovementStatus)
            {
                if (movement is ExplosionMovementData)
                {
                    var explosion = movement as ExplosionMovementData;
                    m_GrenadeType = explosion.grenadeType;
                    m_StartExplosionTime = explosion.StartExplosionTime;
                    haveMovement = true;
                    break;
                }
            }

            if(!haveMovement) m_BulletBase.Release();

            switch (m_GrenadeType) 
            {
                case GrenadeType.Drop:
                    m_BulletBase.m_Velocity = new Vector3();
                    Vector2 moveRange = GameDirector.Instance.m_MoveRange;
                    transform.position= new Vector3(Random.Range(-moveRange.x, moveRange.x), Random.Range(-moveRange.y, moveRange.y), 0);
                    m_Timer = m_StartExplosionTime;

                    m_Collider = GetComponent<CircleCollider2D>();
                    if (m_Collider) m_Collider.enabled = false;
                    break;
                default:
                    break;
            }

            m_IsExplosion = false;
        }
    
        //起爆までのカウント更新
        public void Movement(Transform transform, ref Vector3 velocity)
        {
            if (m_Timer > 0.0f)
            {
                m_Timer -= Time.deltaTime;

                return;
            }

            if (m_GrenadeType == GrenadeType.Drop)
            {
                if (m_IsExplosion) return;

                StartExplosion();
            }
        }

        //起爆、周囲の敵にダメージ
        void StartExplosion()
        {
            m_IsExplosion = true;
            if (m_Collider) m_Collider.enabled = true;
            var bullet = m_BulletBase as BulletBall;
            bullet.Explosion();
        }
    }
}
