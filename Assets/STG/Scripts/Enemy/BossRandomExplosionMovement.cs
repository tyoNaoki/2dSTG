using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.STG.Weapon;
using Unity.STG.Game;
using App.BaseSystem.DataStores.ScriptableObjects.Status;

namespace Unity.STG.Enemy
{
    public class BossRandomExplosionMovement : BossMovementBase
    {
        public BossExplosionMovementStatus Status;

        public override void OnStart()
        {
            if (!Status) return;
            
            Vector2 moveRange = GameDirector.Instance.m_MoveRange;

            var explosions = new List<Vector3>();

            m_Animator.SetTrigger("Spell");

            Invoke("FinishAction", Status.ActionTime);
        }

        private void FinishAction()
        {
            OnFinish.Invoke();
        }
    }
}
