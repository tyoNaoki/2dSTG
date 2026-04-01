using UnityEngine;
using Unity.STG.Game;
using Unity.STG.Player;

namespace Unity.STG.Enemy {
    public class EnemyFollowPlayerMovement : MovementBase
    {
        PlayerController m_Player;

        private void Start()
        {
            m_Player = PlayerController.m_Player;
        }

        // Update is called once per frame
        public override void OnMovement() 
        {
            if (m_Player != null)
            {
                transform.position += GameDirector.Instance.CurrentStageScrollVelocity * Time.deltaTime;
                Vector3 direction = (m_Player.transform.position - transform.position).normalized;
                transform.position += direction * m_MoveSpeed * Time.deltaTime;
                m_Enemy.AnimRotation = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            }
            else {
                Debug.Log("Player is null");
            }
        }
    }
}
