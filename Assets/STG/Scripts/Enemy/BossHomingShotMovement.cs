using UnityEngine;
using Unity.STG.Weapon;
using Unity.STG.Game;
using App.BaseSystem.DataStores.ScriptableObjects.Status;

namespace Unity.STG.Enemy
{
    public class BossHomingShotMovement : BossMovementBase
    {
        public enum Action
        { 
            Start,
            Moving,
            Finish
        }

        public BossEnemyHomingShotStatus status;

        private float m_MoveTime;
        private float m_MoveRadius;
        private int m_AttackCount;

        private Vector3 m_StartPosition;
        private float m_ActionTimer;
        private Action m_Action;
        private bool m_IsRightMove;
        private int m_AttackIndex;

        private const float m_StartDelayTime = 1.0f;
        private const float m_FinishDelayTime = 2.0f;

        public override void OnStart()
        {
            if (!status||!UseWeapon.Owner) return;

            m_StartPosition = UseWeapon.Owner.transform.position;

            m_MoveTime = status.MoveTime;
            m_MoveRadius = status.MoveRadius;
            m_AttackCount = status.AttackCount;

            m_Action = Action.Start;
            m_ActionTimer = m_StartDelayTime;
            m_AttackIndex = 1;

            m_IsRightMove = ((int)Random.Range(0, 10) % 2) == 1;
        }

        public override void OnUpdate()
        {
            switch (m_Action)
            {
                case Action.Start:
                    StartMove();
                    break;
                case Action.Moving:
                    Moving();
                    break;
                case Action.Finish:
                    FinishMove();
                    break;
            }
        }

        private Vector3 CalcMovePosition(Vector3 startPosition,float radius,float ratio,bool IsRight)
        {
            Vector3 center = startPosition - new Vector3(0, radius, 0);

            float radian = 0.0f;

            if (IsRight)
            {
                radian = (ratio * 360.0f + 90.0f) * Mathf.Deg2Rad;
            }
            else
            { 
                radian = (ratio * -360.0f + 90.0f) * Mathf.Deg2Rad;
            }

            return center + new Vector3(radius * Mathf.Cos(radian), radius * Mathf.Sin(radian), 0);
        }

        private void StartMove()
        {
            if (m_ActionTimer > 0.0f)
            {
                m_ActionTimer -= Time.deltaTime;
                return;
            }

            UseWeapon.Owner.transform.position = CalcMovePosition(
                m_StartPosition,
                m_MoveRadius,
                0,
                m_IsRightMove
                );

            m_ActionTimer = m_MoveTime;
            m_Action = Action.Moving;
            m_Animator.SetBool("Move",true);
        }

        private void Moving()
        {
            if (m_ActionTimer < 0.0f)
            {
                UseWeapon.Owner.transform.position = CalcMovePosition(
                    m_StartPosition,
                    m_MoveRadius,
                    1.0f,
                    m_IsRightMove
                    );

                m_ActionTimer = m_FinishDelayTime;
                m_Action = Action.Finish;
                m_Animator.SetBool("Move", false);
                return;
            }

            m_ActionTimer -= Time.deltaTime;

            float ratio = (m_MoveTime - m_ActionTimer) / m_MoveTime;

            UseWeapon.Owner.transform.position = CalcMovePosition(
                m_StartPosition,
                m_MoveRadius,
                Mathf.Lerp(0.0f, 1.0f,ratio),
                m_IsRightMove
                );

            if (ratio >= (m_AttackIndex * (1.0f / m_AttackCount)))
            {
                m_AttackIndex++;
                UseWeapon.TryShoot();
            }
        }

        private void FinishMove()
        {
            if (m_ActionTimer > 0.0f)
            {
                m_ActionTimer -= Time.deltaTime;
                return;
            }

            OnFinish.Invoke();
        }
    }
}
