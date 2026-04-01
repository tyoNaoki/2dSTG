using UnityEngine;
using Unity.STG.Game;
using Unity.STG.Utiles;
using App.BaseSystem.DataStores.ScriptableObjects.Status;

namespace Unity.STG.Weapon
{
    public class BulletHomingMovement : MonoBehaviour,IBulletMovement
    {
        public float m_FinishHitTime { get; set; }
        public MinMaxVector3 m_InitVelocityRange { get; set; }

        [SerializeField] bool limitAcceleration = true;
        [SerializeField, Min(0)] float maxAcceleration = 1;

        Transform m_HomingTarget;
        BulletBall m_Bullet;

        //加速度
        Vector3 m_Acceleration;
        //ホーミング時間
        private float time;

        void Awake()
        {
            m_Bullet = GetComponent<BulletBall>();

            m_Bullet.OnInitialize += OnInitialize;
        }

        void OnInitialize(WeaponController controller, BulletStatus status)
        {
            m_HomingTarget = GetClosetEnemy(controller);
            if (m_HomingTarget == null)
            {
                m_Bullet.Release();
                return;
            }

            bool haveMovement = false;
            foreach (var movement in status.MovementStatus)
            {
                if (movement is HomingMovementData)
                {
                    var homing = movement as HomingMovementData;
                    m_InitVelocityRange = homing.InitVelocityRange;
                    m_FinishHitTime = homing.FinishHitTime;
                    haveMovement = true;
                    break;
                }
            }

            if (!haveMovement) 
            {
                m_Bullet.Release();
                return;
            }

            m_Bullet.OnPlaySound(BulletBase.BulletSoundType.Attack);
            time = m_FinishHitTime;
            m_Bullet.m_Velocity = new Vector3(Random.Range(m_InitVelocityRange.Min.x,m_InitVelocityRange.Max.x), Random.Range(m_InitVelocityRange.Min.y, m_InitVelocityRange.Max.y), 0);
        }

        public void Movement(Transform transform, ref Vector3 velocity) 
        {
            if (m_Bullet.m_IsDestroy) return;

            if (m_HomingTarget == null||!m_HomingTarget.gameObject.activeSelf) 
            {
                m_Bullet.m_MoveType = BulletBase.BulletMoveType.Normal;
                return;
            }

            //ホーミング速度計算
            m_Acceleration = 2f / (time * time) * (m_HomingTarget.position - transform.position - time * velocity);

            if (limitAcceleration && m_Acceleration.sqrMagnitude > maxAcceleration * maxAcceleration)
            {
                m_Acceleration = m_Acceleration.normalized * maxAcceleration;
            }

            time -= Time.deltaTime;
            if (time < 0f)
            {
                m_Bullet.Release();
                return;
            }

            velocity += new Vector3(m_Acceleration.x*Time.deltaTime, m_Acceleration.y*Time.deltaTime, 0);
            Vector3 newPosition = transform.position + velocity * Time.deltaTime;

            //画面外に出た場合、プールに返却
            if (newPosition.x > GameDirector.Instance.m_MoveRange.x ||
                newPosition.x < -GameDirector.Instance.m_MoveRange.x||
                newPosition.y > GameDirector.Instance.m_MoveRange.y ||
                newPosition.y < -GameDirector.Instance.m_MoveRange.y
                ) {
                m_Bullet.Release();
                return;
            } 

            transform.position = new Vector3(newPosition.x, newPosition.y, transform.position.z);
        }

            /// <summary>　周囲の一番近い敵を取得する
        private Transform GetClosetEnemy(WeaponController controller)
        {
            var enemies = controller.m_DetectionEnemies;
            if (enemies == null || enemies.Length == 0)
            {
                return null;
            }

            int randomIndex = Random.Range(0, enemies.Length);
            return enemies[randomIndex].transform;
        }
    }
}
