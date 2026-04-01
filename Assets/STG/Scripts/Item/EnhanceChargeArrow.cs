
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.STG.Weapon;

namespace Unity.STG.Item
{
    public class EnhanceChargeArrow : WeaponEnhancementBase
    {
        private int m_FullChargeBurstCount = 5;
        private int m_NonChargeBurstCount = 1;

        private void OnEnable()
        {
            OnInitialize += Initialize;
        }
        
        private void Initialize()
        {
            m_NonChargeBurstCount = enhanceWeapon.m_Status.BurstShotCount;
        }

        private void Update()
        {
            ApplyEffect();
        }

        public override void ApplyEffect()
        {
            if (enhanceWeapon.m_Status.ShootType == WeaponShootType.Charge) {
                bool isFullCharge = enhanceWeapon.CurrentCharge >= 1.0f;
                bool overHalfCharge = enhanceWeapon.CurrentCharge >= 0.5f;

                //フルチャージ時、バースト回数を増やす
                enhanceWeapon.m_Status.BurstShotCount =
                isFullCharge ?
                m_FullChargeBurstCount :
                m_NonChargeBurstCount;

                //フルチャージ時、反射弾に変更
                enhanceWeapon.CurrentBulletMoveType =
                    isFullCharge ?
                    BulletBase.BulletMoveType.Reflection :
                    BulletBase.BulletMoveType.Normal;

                //半チャージ時、貫通弾
                enhanceWeapon.CurrentBulletType = overHalfCharge?BulletType.Penetration:BulletType.Normal;

                enhanceWeapon.m_BulletStatus.OnInitialize += ArrowAnimation;
            }
        }

        public void ArrowAnimation(BulletBase bullet, IBulletMovement movement)
        {
            if (bullet.CheckIfBoolExists(bullet.m_Animator, "IsPenetration"))
            {
                bullet.m_Animator.SetBool("IsPenetration", bullet.InitialCharge >= 0.5f);
            }
        }

        public override void RemoveEffect()
        {
            if (enhanceWeapon.m_Status.ShootType == WeaponShootType.Charge)
            {
                enhanceWeapon.m_Status.BurstShotCount = m_NonChargeBurstCount;

                enhanceWeapon.CurrentBulletMoveType = BulletBase.BulletMoveType.Normal;

                enhanceWeapon.m_BulletStatus.OnInitialize -= ArrowAnimation;
            }
        }
    }
}
