using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.STG.Weapon;
using Unity.STG.Utiles;
using App.BaseSystem.DataStores.ScriptableObjects.Status;

namespace Unity.STG.Item
{
    public class EnhanceSwordMagicGenerateCountUp : WeaponEnhancementBase
    {
        public int GenerateCountUpNum;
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
            if (enhanceWeapon.m_BulletStatus is not SelfTrackingBulletStatus)
            {
                Debug.LogError(enhanceWeapon.WeaponID + " is have not SelfTrackingBulletStatus");
                return;
            }

            var status = enhanceWeapon.m_BulletStatus as SelfTrackingBulletStatus;
            status.MaxGenerateCount += GenerateCountUpNum;
        }

        public override void RemoveEffect()
        {
            if (enhanceWeapon.m_BulletStatus is not SelfTrackingBulletStatus) return;

                var status = enhanceWeapon.m_BulletStatus as SelfTrackingBulletStatus;
            status.MaxGenerateCount -= GenerateCountUpNum;
        }
    }
}
