using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.STG.Weapon;

namespace Unity.STG.Item
{
    [System.Serializable]
    public struct EnhanceInfo
    {
        public EnhanceStatusBase enhanceStatus;
        public float ApplyValue;
    }

    public class EnhanceStatusItem : WeaponEnhancementBase
    {
        public List<EnhanceInfo> enhanceEffects;

        private void Awake()
        {
            OnInitialize += ApplyEffect;
        }

        public override void ApplyEffect()
        {
            foreach (var enhance in enhanceEffects)
            {
                enhance.enhanceStatus.EnhanceApplyEffect(this,enhance.ApplyValue);
            }
        }

        public override void RemoveEffect()
        {
            foreach (var enhance in enhanceEffects)
            {
                enhance.enhanceStatus.EnhanceRemoveEffect(this);
            }
        }
    }
}
