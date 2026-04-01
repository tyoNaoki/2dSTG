using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.STG.Weapon;
using Unity.STG.Utiles;

namespace Unity.STG.Item
{
    public class EnhanceAddCharge : WeaponEnhancementBase
    {
        private WeaponShootType m_PreShootType;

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
            m_PreShootType = enhanceWeapon.m_Status.ShootType;
            enhanceWeapon.m_Status.ShootType = WeaponShootType.Charge;

            enhanceWeapon.m_BulletStatus.OnInitialize += AddCharge;
        }

        public void AddCharge(BulletBase bullet, IBulletMovement movement)
        {
            bullet.m_BulletDamage = bullet.m_BulletDamage + enhanceWeapon.m_Status.ChargeBulletDamageRange.GetValueFromRatio(bullet.InitialCharge);
            bullet.m_BulletSpeed = bullet.m_BulletSpeed + enhanceWeapon.m_Status.ChargeBulletSpeedRange.GetValueFromRatio(bullet.InitialCharge);
            bullet.m_Velocity = bullet.m_BulletSpeed * bullet.transform.up;
        }

        public override void RemoveEffect()
        {
            enhanceWeapon.m_Status.ShootType = m_PreShootType;
            enhanceWeapon.m_BulletStatus.OnInitialize -= AddCharge;
        }
    }
}
