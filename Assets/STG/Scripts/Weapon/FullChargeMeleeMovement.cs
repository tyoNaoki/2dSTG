using UnityEngine;
using Unity.STG.Game;
using Unity.STG.Utiles;
using App.BaseSystem.DataStores.ScriptableObjects.Status;

namespace Unity.STG.Weapon
{
    public class FullChargeMeleeMovement : MonoBehaviour, IBulletMovement
    {
        private float BulletSpeed = 50.0f;
        private float m_MaxLifeTime = 2.0f;
        BulletBase m_Bullet;

        public void Intialize()
        {
            m_Bullet = GetComponent<BulletBase>();
            
            m_Bullet.m_Velocity = transform.up * BulletSpeed;

            //再更新
            m_Bullet.CancelInvoke("Release");
        }

        private void Update()
        {
            Movement(m_Bullet.transform,ref m_Bullet.m_Velocity);
        }

        /// <summary>　直進
        public void Movement(Transform transform, ref Vector3 velocity)
        {
            Vector3 newPosition = transform.position + velocity * Time.deltaTime;

            //ステージ外
            //画面外に出た場合、プールに返却
            if (newPosition.x > GameDirector.Instance.m_MoveRange.x ||
                newPosition.x < -GameDirector.Instance.m_MoveRange.x ||
                newPosition.y > GameDirector.Instance.m_MoveRange.y ||
                newPosition.y < -GameDirector.Instance.m_MoveRange.y
                )
            {
                m_Bullet.Release();
                return;
            }

            transform.position = newPosition;
        }
    }
}
