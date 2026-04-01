using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.STG.Weapon;
using App.BaseSystem.DataStores.ScriptableObjects.Status;

namespace Unity.STG.Item
{

    public class EnhanceLightningAddDebuffSkill : WeaponEnhancementBase
    {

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
            if (enhanceWeapon.m_BulletStatus is not LightningBulletStatus)
            {
                Debug.LogError(enhanceWeapon.WeaponID + " is have not LightningBulletStatus");
                return;
            }

            var status = enhanceWeapon.m_BulletStatus as LightningBulletStatus;
            status.CanTakeDamageDebuff = true;
        }

        public override void RemoveEffect()
        {
            if (enhanceWeapon.m_BulletStatus is not LightningBulletStatus) return;

            var status = enhanceWeapon.m_BulletStatus as LightningBulletStatus;
            status.CanTakeDamageDebuff = false;
        }
    }
}
