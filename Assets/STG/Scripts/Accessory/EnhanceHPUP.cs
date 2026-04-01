using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.STG.Player;
using Unity.STG.Game;

namespace Unity.STG.Item
{
    public class EnhanceHPUP : AccessoryEnhanceBase
    {
        public float healthUpNum;

        public override void ApplyEffect()
        {
            var health = PlayerController.m_Player.GetComponent<Health>();
            health.AddMaxHealth(healthUpNum);
        }

        public override void RemoveEffect()
        {
            if (PlayerController.m_Player == null) return;

            var health = PlayerController.m_Player.GetComponent<Health>();
            health.RemoveMaxHealth();
        }
    }
}
