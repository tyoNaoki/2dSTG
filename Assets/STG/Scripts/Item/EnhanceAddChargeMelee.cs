using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.STG.Weapon;
using Unity.STG.Utiles;


namespace Unity.STG.Item
{
    public class EnhanceAddChargeMelee : WeaponEnhancementBase
    {
        private WeaponShootType m_PreShootType;
        public Vector3 HalfChargeScaleUpNum;
        public Vector3 HalfChargeShotCorrectPosition;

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

            //半分チャージ時、攻撃範囲を上げる。
            if (bullet.InitialCharge > 0.5f) 
            {
                var melee = bullet as BulletMelee;
                melee.m_BulletScale = bullet.m_BulletScale + HalfChargeScaleUpNum;
                melee.SetSize(bullet.m_BulletScale);
                
                //攻撃範囲増加に合わせて、ポジション調整
                melee.transform.position = CalcHalfBulletPosition(bullet);
            }
        }

        public override void RemoveEffect()
        {
            enhanceWeapon.m_Status.ShootType = m_PreShootType;
            enhanceWeapon.m_BulletStatus.OnInitialize -= AddCharge;
        }

        private Vector3 CalcHalfBulletPosition(BulletBase bullet)
        {
            float angle = bullet.transform.rotation.eulerAngles.z;
            float radians = angle * Mathf.Deg2Rad;
            float cos = Mathf.Cos(radians);
            float sin = Mathf.Sin(radians);

            return enhanceWeapon.Owner.transform.position +
                        new Vector3(
                        HalfChargeShotCorrectPosition.x * cos - HalfChargeShotCorrectPosition.y * sin,
                        HalfChargeShotCorrectPosition.x * sin + HalfChargeShotCorrectPosition.y * cos,
                        0
                        );
        }
    }
}
