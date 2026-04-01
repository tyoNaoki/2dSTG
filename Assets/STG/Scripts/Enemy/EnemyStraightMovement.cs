using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.STG.Game;

namespace Unity.STG.Enemy {
    public class EnemyStraightMovement : MovementBase
    {
        private Vector3 m_Velocity;

        public void Start()
        {
            m_Velocity = transform.rotation * Vector3.up;
        }

        public override void OnMovement()
        {
            
            transform.position += m_Velocity * m_MoveSpeed * Time.deltaTime;
            transform.position += GameDirector.Instance.CurrentStageScrollVelocity * Time.deltaTime;

            if (transform.position.y < -GameDirector.Instance.m_MoveRange.y)
            {
                m_Enemy.Release();
                return;
            }
        }
    }
}
