using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.STG.Player;
using Unity.STG.Game;

namespace Unity.STG.Item
{
    public class EnhanceAddAutoHeal : AccessoryEnhanceBase
    {
        public float HealNum;

        public float HealTime;

        private Health m_Health = null;

        private float m_CurrentHealTime;

        public override void ApplyEffect()
        {
            m_Health = PlayerController.m_Player.GetComponent<Health>();
            m_CurrentHealTime = HealTime;
        }

        public override void RemoveEffect()
        {
            m_Health = null;
        }

        // Update is called once per frame
        void Update()
        {
            if (m_Health == null||GameDirector.Instance.CurrentGameState!=GameState.GamePlay) return;

            if (m_CurrentHealTime > 0.0f)
            {
                m_CurrentHealTime -= Time.deltaTime;
                return;
            }

            //ëŒè€Ç…é©ìÆÉqÅ[Éã
            if (m_Health.m_CurrentHealth < m_Health.m_CurrentMaxHealth)
            {
                m_Health.TakeHeal(HealNum);
                m_CurrentHealTime = HealTime;
            }

        }
    }
}
