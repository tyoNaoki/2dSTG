using UnityEngine;
using Unity.STG.Item;

namespace Unity.STG.Item
{
    public enum EnhanceWeaponStatusCategory
    { 
        AttackRate,
        SpreadAngle,
        OneShotCount,
        BurstShotCount,
        MaxAmmoUp,
        ReloadRate,
        MaxChargeDuration,
        ChargeDamageRange,
        ChargeSpeedRange
    }

    [CreateAssetMenu(fileName = "EnhanceWeapon", menuName = "ScriptableObject/Data/Shop/Item/EnhanceStatus/EnhanceWeaponStatus")]
    public class EnhanceWeaponStatus : EnhanceStatusBase
    {
        public EnhanceWeaponStatusCategory m_StatusCategory;
        private float m_Value;
        
        public override void EnhanceApplyEffect(EnhanceStatusItem item, float value)
        {
            m_Value = value;
            switch (m_StatusCategory)
            {
                case EnhanceWeaponStatusCategory.AttackRate:
                    AttackRate(item,value);
                    break;
                case EnhanceWeaponStatusCategory.SpreadAngle:
                    SpreadAngle(item,value);
                    break;
                case EnhanceWeaponStatusCategory.OneShotCount:
                    OneShotCount(item,(int)value);
                    break;

                case EnhanceWeaponStatusCategory.BurstShotCount:
                    BurstShotCount(item,(int)value);
                    break;
                case EnhanceWeaponStatusCategory.MaxAmmoUp:
                    MaxAmmoUp(item,(int)value);
                    break;
                case EnhanceWeaponStatusCategory.ReloadRate:
                    ReloadRate(item, value);
                    break;
                case EnhanceWeaponStatusCategory.MaxChargeDuration:
                    MaxChargeDuration(item,value);
                    break;
                case EnhanceWeaponStatusCategory.ChargeDamageRange:
                    ChargeDamageRange(item,value);
                    break;
                case EnhanceWeaponStatusCategory.ChargeSpeedRange:
                    ChargeSpeedRange(item,value);
                    break;
                default:
                    break;
            }
        }

        public override void EnhanceRemoveEffect(EnhanceStatusItem item)
        {
            switch (m_StatusCategory)
            {
                case EnhanceWeaponStatusCategory.AttackRate:
                    RemoveAttackRate(item);
                    break;
                case EnhanceWeaponStatusCategory.SpreadAngle:
                    RemoveSpreadAngle(item);
                    break;
                case EnhanceWeaponStatusCategory.OneShotCount:
                    RemoveOneShotCount(item);
                    break;
                case EnhanceWeaponStatusCategory.BurstShotCount:
                    RemoveBurstShotCount(item);
                    break;
                case EnhanceWeaponStatusCategory.MaxAmmoUp:
                    RemoveMaxAmmoUp(item);
                    break;
                case EnhanceWeaponStatusCategory.ReloadRate:
                    RemoveReloadRate(item);
                    break;
                case EnhanceWeaponStatusCategory.MaxChargeDuration:
                    RemoveMaxChargeDuration(item);
                    break;
                case EnhanceWeaponStatusCategory.ChargeDamageRange:
                    RemoveChargeDamageRange(item);
                    break;
                case EnhanceWeaponStatusCategory.ChargeSpeedRange:
                    RemoveChargeSpeedRange(item);
                    break;
                default:
                    break;
            }
        }

        public void AttackRate(EnhanceStatusItem item,float value)
        {
            if (value >= 100.0f)
            {
                //Š|‚¯‚é”’l‚ğ0‚É‚È‚é‚Ì‚ğ–h‚®
                value = 90.0f;
                m_Value = 90.0f;
            }
            item.enhanceWeapon.m_Status.DelayBetweenShots *= 1.0f - (value / 100.0f);
        }

        public void RemoveAttackRate(EnhanceStatusItem item)
        {
            item.enhanceWeapon.m_Status.DelayBetweenShots /= 1.0f - (m_Value / 100.0f);
        }

        public void SpreadAngle(EnhanceStatusItem item, float value)
        {
            float newAngle = item.enhanceWeapon.m_Status.BulletSpreadAngle + value;

            if (newAngle < 0) {
                item.enhanceWeapon.m_Status.BulletSpreadAngle = 0.0f;
                return;
            } 

            item.enhanceWeapon.m_Status.BulletSpreadAngle += value;
        }

        public void RemoveSpreadAngle(EnhanceStatusItem item)
        {
            item.enhanceWeapon.m_Status.BulletSpreadAngle -= m_Value;
        }

        public void OneShotCount(EnhanceStatusItem item, int value)
        {
            int newShotCount = item.enhanceWeapon.m_Status.BulletsPerShot + value;

            if (newShotCount < 1)
            {
                item.enhanceWeapon.m_Status.BulletsPerShot = 1;
                return;
            }
            
            item.enhanceWeapon.m_Status.BulletsPerShot += value;
        }

        public void RemoveOneShotCount(EnhanceStatusItem item)
        {
            item.enhanceWeapon.m_Status.BulletsPerShot -= (int)m_Value;
        }

        public void BurstShotCount(EnhanceStatusItem item, int value)
        {
            int newShotCount = item.enhanceWeapon.m_Status.BurstShotCount + value;

            if (newShotCount < 1) newShotCount = 1;

            item.enhanceWeapon.m_Status.BurstShotCount = newShotCount;
        }

        public void RemoveBurstShotCount(EnhanceStatusItem item)
        {
            item.enhanceWeapon.m_Status.BurstShotCount -= (int)m_Value;
        }

        public void MaxAmmoUp(EnhanceStatusItem item,int value)
        {
            item.enhanceWeapon.m_Status.MaxAmmo += value;
        }

        public void RemoveMaxAmmoUp(EnhanceStatusItem item)
        {
            item.enhanceWeapon.m_Status.MaxAmmo -= (int)m_Value;
        }

        public void ReloadRate(EnhanceStatusItem item, float value)
        {
            item.enhanceWeapon.m_Status.AmmoReloadRate += value;
        }

        public void RemoveReloadRate(EnhanceStatusItem item)
        {
            item.enhanceWeapon.m_Status.AmmoReloadRate -= m_Value;        
        }

        public void MaxChargeDuration(EnhanceStatusItem item, float value)
        {
            item.enhanceWeapon.m_Status.MaxChargeDuration *= 1.0f - (value/100.0f);
        }

        public void RemoveMaxChargeDuration(EnhanceStatusItem item)
        {
            item.enhanceWeapon.m_Status.MaxChargeDuration /= 1.0f - (m_Value / 100);
        }

        public void ChargeDamageRange(EnhanceStatusItem item,float value)
        {
            item.enhanceWeapon.m_Status.ChargeBulletDamageRange.Max *= value;
        }

        public void RemoveChargeDamageRange(EnhanceStatusItem item)
        {
            item.enhanceWeapon.m_Status.ChargeBulletDamageRange.Max /= m_Value;
        }

        public void ChargeSpeedRange(EnhanceStatusItem item, float value)
        {
            item.enhanceWeapon.m_Status.ChargeBulletSpeedRange.Max *= value;
        }

        public void RemoveChargeSpeedRange(EnhanceStatusItem item)
        {
            item.enhanceWeapon.m_Status.ChargeBulletSpeedRange.Max /= m_Value;
        }
    }
}
