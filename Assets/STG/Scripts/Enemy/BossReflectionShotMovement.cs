using UnityEngine;
using Unity.STG.Weapon;
using Unity.STG.Game;


namespace Unity.STG.Enemy
{
    public class BossReflectionShotMovement : BossMovementBase
    {
        public enum ActionState
        { 
            Start,
            Move,
            Finish,
            None
        }

        //public BossEnemyHomingShotStatus status;
        public Vector3 MovePosition;

        private Vector3 m_StartPosition;
        private float m_MoveSpeed = 5.0f;
        private const float m_StartDelayTime = 1.0f;
        private const float m_MoveTime = 4.0f;
        private const float m_ArrivedRange = 0.1f;
        private float m_ActionTimer;
        private ActionState m_CurrentActionState;

        public override void OnStart()
        {
            if (!UseWeapon.Owner) return;

            m_CurrentActionState = ActionState.Start;
            m_StartPosition = UseWeapon.Owner.transform.position;
            m_ActionTimer = m_StartDelayTime;
        }

        public override void OnUpdate()
        {
            if (m_ActionTimer > 0.0f)
            {
                m_ActionTimer -= Time.deltaTime;
                return;
            }

            switch (m_CurrentActionState)
            {
                case ActionState.Start:
                    m_CurrentActionState = ActionState.Move;
                    return;
                case ActionState.Move:
                    if (Move(MovePosition))
                    {
                        StartShot();
                        m_ActionTimer = m_MoveTime;
                        m_CurrentActionState = ActionState.Finish;
                    }
                    break;
                case ActionState.Finish:
                    if (Move(m_StartPosition))
                    {
                        OnFinish.Invoke();
                        m_CurrentActionState = ActionState.None;
                    }
                    break;
                default:
                    break;
            }
        }

        private void StartShot()
        {
            m_Animator.SetTrigger("Shot");
        }

        private bool Move(Vector3 position)
        {
            if (IsArrived(position))
            {
                UseWeapon.Owner.transform.position = position;
                return true;
            }

            Vector3 direction = (position - UseWeapon.Owner.transform.position).normalized;
            UseWeapon.Owner.transform.position += direction * m_MoveSpeed * Time.deltaTime;
            return false;
        }

        private bool IsArrived(Vector3 position)
        {
            float distance = (UseWeapon.Owner.transform.position - position).sqrMagnitude;

            return distance < (m_ArrivedRange * m_ArrivedRange);
        }
    }
}
