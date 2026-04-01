using UnityEngine;
using Unity.STG.Weapon;

namespace Unity.STG.Item {

    public class EnhanceAddPenetration : WeaponEnhancementBase
    {
        private BulletType m_PreBulletType;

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
            m_PreBulletType = enhanceWeapon.CurrentBulletType;
            enhanceWeapon.CurrentBulletType = BulletType.Penetration;
        }

        public override void RemoveEffect()
        {
            enhanceWeapon.CurrentBulletType = m_PreBulletType;
        }
    }
}
