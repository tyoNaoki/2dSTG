using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.STG.Player;

namespace Unity.STG.Item
{
    public class EnhanceSpeedUp : AccessoryEnhanceBase
    {
        public float SpeedUpNum;

        public override void ApplyEffect()
        {
            var player = PlayerController.m_Player;
            player.m_MoveSpeed += SpeedUpNum;
        }

        public override void RemoveEffect()
        {
            if (PlayerController.m_Player == null) return;

            var player = PlayerController.m_Player;
            player.m_MoveSpeed = player.PlayerStatus.Speed;
        }
    }
}
