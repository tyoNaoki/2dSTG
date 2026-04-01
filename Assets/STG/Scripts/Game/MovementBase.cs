using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using Unity.STG.Enemy;

namespace Unity.STG.Game
{
    public abstract class MovementBase : MonoBehaviour
    {
        protected EnemyController m_Enemy;

        public float m_MoveSpeed;
        public bool IsEnableMovement{get;set;}

        public virtual void OnMovement() { }

        protected Actor m_Actor;

        private void Awake()
        {
            m_Actor = GetComponent<Actor>();
            m_Enemy = GetComponent<EnemyController>();
            m_Enemy.SetMovement(this);
        }
    }
}
