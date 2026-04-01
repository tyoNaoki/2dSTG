using UnityEngine;
using Unity.STG.Game;
using Unity.STG.Utiles;
using App.BaseSystem.DataStores.ScriptableObjects.Status;

namespace Unity.STG.Weapon
{
    public class BulletReflectionMovement : MonoBehaviour, IBulletMovement
    {
        public int m_ReflectionMaxCount { get; set; }

        private BulletBase m_BulletBase;

        private int m_CurrentReflectionCount;

        // Start is called before the first frame update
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
                if (movement is ReflectionMovementData)
                {
                    var reflection = movement as ReflectionMovementData;
                    m_ReflectionMaxCount = reflection.ReflectionMaxCount;
                    m_CurrentReflectionCount = 0;
                    haveMovement = true;
                    break;
                }
            }

            m_BulletBase.m_Velocity = status.BulletSpeed * m_BulletBase.transform.up;

            if (!haveMovement) m_BulletBase.Release();
        }

        public void Movement(Transform transform, ref Vector3 velocity)
        {
            Vector3 newPosition = transform.position + velocity * Time.deltaTime;

            if (newPosition.x > GameDirector.Instance.m_MoveRange.x || newPosition.x < -GameDirector.Instance.m_MoveRange.x)
            {
                if (m_CurrentReflectionCount < m_ReflectionMaxCount)
                {
                    velocity.x *= -1;

                    var bullet = GetComponent<BulletBase>();
                    transform.rotation = Quaternion.Euler(new Vector3(0, 0, Mathf.Atan2(velocity.y,velocity.x) * Mathf.Rad2Deg));
                    m_CurrentReflectionCount++;
                    newPosition = transform.position + velocity * Time.deltaTime;
                }
                else
                {
                    m_BulletBase.Release();
                    return;
                }
            }

            if (newPosition.y > GameDirector.Instance.m_MoveRange.y || newPosition.y < -GameDirector.Instance.m_MoveRange.y)
            {
                if (m_CurrentReflectionCount < m_ReflectionMaxCount)
                {
                    velocity.y *= -1;
                    var bullet = GetComponent<BulletBase>();
                    transform.rotation = Quaternion.Euler(new Vector3(0, 0,
                        Mathf.Atan2(velocity.y, velocity.x) * Mathf.Rad2Deg));

                    m_CurrentReflectionCount++;
                    newPosition = transform.position + velocity * Time.deltaTime;
                }
                else
                {
                    m_BulletBase.Release();
                    return;
                }
            }

            transform.position = newPosition;
        }
    }
}
