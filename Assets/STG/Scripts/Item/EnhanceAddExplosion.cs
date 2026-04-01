using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.STG.Weapon;

namespace Unity.STG.Item
{
    public class EnhanceAddExplosion : WeaponEnhancementBase
    {
        private BulletType m_PreShooType;

        private void OnEnable()
        {
            OnInitialize += Initialize;
        }

        private void Initialize()
        {
            m_PreShooType = enhanceWeapon.CurrentBulletType;
            enhanceWeapon.CurrentBulletType = BulletType.Explosion;
        }

        public override void ApplyEffect(){}

        public override void RemoveEffect()
        {
            enhanceWeapon.CurrentBulletType = m_PreShooType;
        }
    }
}

