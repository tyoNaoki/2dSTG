using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.STG.Weapon;

namespace Unity.STG.Item
{
    

    public class EnhanceReflectionUp : WeaponEnhancementBase
    {
        public int ReflectionUpNum;

        private void OnEnable()
        {
            OnInitialize += Initialize;
        }

        private void Initialize()
        {
            ApplyEffect();
        }
        public override void ApplyEffect()
        {
            enhanceWeapon.m_BulletStatus.OnInitialize += ReflectionUp;
        }

        public void ReflectionUp(BulletBase bullet, IBulletMovement movement)
        {
            if (movement is not BulletReflectionMovement) return;

            var reflection = movement as BulletReflectionMovement;
            reflection.m_ReflectionMaxCount += ReflectionUpNum;
        }

        public override void RemoveEffect()
        {
            enhanceWeapon.m_BulletStatus.OnInitialize -= ReflectionUp;
        }
    }
}
