using UnityEngine;
using Unity.STG.Game;
using Unity.STG.Player;

namespace Unity.STG.Enemy
{
    public class EnemyChargeMovement : MovementBase
    {
        public enum MoveState
        { 
            StraightMove,
            Wait,
            ChargeMove
        }

        [SerializeField] float ChangeStraightMoveTime = 0.1f;
        [SerializeField] float ChangeWaitTime = 0.05f;

        PlayerController m_Player;
        
        MoveState m_MoveState;
        float m_CurrentTimer;
        float m_StartSpeed;

        public void Start()
        {
            m_Player = PlayerController.m_Player;
        }

        private void OnEnable()
        {
            m_MoveState = MoveState.StraightMove;
            m_CurrentTimer = ChangeStraightMoveTime;
            m_StartSpeed = Random.Range(1.0f,3.0f);
        }

        // Update is called once per frame
        public override void OnMovement()
        {
            if (m_Player != null)
            {
                switch (m_MoveState)
                {
                    case MoveState.StraightMove:
                        if (m_CurrentTimer <= 0.0f)
                        {
                            m_CurrentTimer = ChangeWaitTime;
                            m_MoveState = MoveState.Wait;
                            return;
                        }

                        StraightMove();
                        break;
                    case MoveState.Wait:
                            
                        if (m_CurrentTimer <= 0.0f)
                        {
                            m_MoveState = MoveState.ChargeMove;
                            return;
                        }

                        break;
                    case MoveState.ChargeMove:
                        Charge();
                        break;
                }

                if (m_CurrentTimer > 0.0f)
                {
                    m_CurrentTimer -= Time.deltaTime;
                }
            }
            else
            {
                Debug.Log("Player is null");
            }
        }

        void StraightMove()
        {
            transform.position += GameDirector.Instance.CurrentStageScrollVelocity * Time.deltaTime * m_StartSpeed;
        }

        void Charge()
        {
            transform.position += GameDirector.Instance.CurrentStageScrollVelocity * Time.deltaTime;
            Vector3 direction = (m_Player.transform.position - transform.position).normalized;
            transform.position += direction * m_MoveSpeed * Time.deltaTime;
            m_Enemy.AnimRotation = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        }
    }
}
