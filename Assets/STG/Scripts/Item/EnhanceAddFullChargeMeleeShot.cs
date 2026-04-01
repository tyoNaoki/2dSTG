using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.STG.Weapon;

namespace Unity.STG.Item
{
    public class EnhanceAddFullChargeMeleeShot : WeaponEnhancementBase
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
            enhanceWeapon.m_BulletStatus.OnInitialize += FullChargeMeleeShot;
        }

        public void FullChargeMeleeShot(BulletBase bullet, IBulletMovement movement)
        {
            if (enhanceWeapon.m_Status.ShootType == WeaponShootType.Charge)
            {
                //フルチャージ時、近接攻撃を遠距離に飛ばす
                if (bullet.InitialCharge >= 1.0f)
                {
                    var charge = movement as FullChargeMeleeMovement;
                    charge.enabled = true;
                    charge.Intialize();
                    bullet.m_Animator.SetBool("IsFullChargeShot",true);
                }
                else
                {
                    var charge = movement as FullChargeMeleeMovement;
                    charge.enabled = false;
                    bullet.m_Animator.SetBool("IsFullChargeShot", false);
                }
            }
        }

        public override void RemoveEffect()
        {
            enhanceWeapon.m_BulletStatus.OnInitialize -= FullChargeMeleeShot;
        }
    }
}
