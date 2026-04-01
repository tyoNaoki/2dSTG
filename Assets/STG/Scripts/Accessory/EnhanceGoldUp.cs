using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.STG.Player;

namespace Unity.STG.Item
{
    public class EnhanceGoldUp : AccessoryEnhanceBase
    {
        public int GoldPercentage;

        public override void ApplyEffect()
        {
            var player = PlayerController.m_Player;
            player.GoldModificationFunc = new Func<int,int>((gold) => gold * GoldPercentage);
        }

        public override void RemoveEffect()
        {
            if (PlayerController.m_Player == null) return;

            var player = PlayerController.m_Player;
            player.GoldModificationFunc = null;
        }
    }

}