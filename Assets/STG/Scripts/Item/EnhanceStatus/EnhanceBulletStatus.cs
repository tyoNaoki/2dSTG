using UnityEngine;
using Unity.STG.Item;
using Unity.STG.Weapon;

namespace Unity.STG.Item
{
    public enum BulletStatusTarget
    {
        Damage,
        Speed,
        Size,
        ExplosionRadius,
        ExplosionTime
    }

    [CreateAssetMenu(fileName = "EnhanceBullet",menuName = "ScriptableObject/Data/Shop/Item/EnhanceStatus/EnhanceBulletStatus")]
    public class EnhanceBulletStatus : EnhanceStatusBase
    {
        public BulletStatusTarget StatusTarget;
        private float m_Value;

        public override void EnhanceApplyEffect(EnhanceStatusItem item, float value)
        {
            var bullet = item.enhanceWeapon.m_BulletStatus;
            m_Value = value;
            switch (StatusTarget)
            {
                case BulletStatusTarget.Damage:
                    bullet.OnInitialize += BulletDamageEffect;
                    break;
                case BulletStatusTarget.Speed:
                    bullet.OnInitialize += BulletSpeedEffect;
                    break;
                case BulletStatusTarget.Size:
                    bullet.OnInitialize += BulletSizeEffect;
                    break;
                case BulletStatusTarget.ExplosionRadius:
                    bullet.OnInitialize += BulletExplosionRadius;
                    break;
                case BulletStatusTarget.ExplosionTime:
                    bullet.OnInitialize += BulletExplosionTime;
                    break;
                default:
                    break;
            }
        }

        public override void EnhanceRemoveEffect(EnhanceStatusItem item)
        {
            var bullet = item.enhanceWeapon.m_BulletStatus;
            switch (StatusTarget)
            {
                case BulletStatusTarget.Damage:
                    bullet.OnInitialize -= BulletDamageEffect;
                    break;
                case BulletStatusTarget.Speed:
                    bullet.OnInitialize -= BulletSpeedEffect;
                    break;
                case BulletStatusTarget.Size:
                    bullet.OnInitialize -= BulletSizeEffect;
                    break;
                case BulletStatusTarget.ExplosionRadius:
                    bullet.OnInitialize -= BulletExplosionRadius;
                    break;
                case BulletStatusTarget.ExplosionTime:
                    bullet.OnInitialize -= BulletExplosionTime;
                    break;
                default:
                    break;
            }
        }

        public void BulletDamageEffect(BulletBase bullet, IBulletMovement movement)
        {
            bullet.m_BulletDamage *= 1.0f + (m_Value / 100.0f);
        }

        public void BulletSpeedEffect(BulletBase bullet, IBulletMovement movement)
        {
            float speedModifier = 1.0f + (m_Value / 100.0f);

            //‘¬“x‚ª‚OˆÈ‰º‚É‚È‚é‚Ì‚ð–h‚®
            if (speedModifier <= 0.0f)
            {
                speedModifier = 0.1f;
            }

            bullet.m_BulletSpeed *= speedModifier;
            bullet.m_Velocity *= speedModifier;
        }

        public void BulletSizeEffect(BulletBase bullet, IBulletMovement movement)
        {
            float sizeModifier = 1.0f + (m_Value / 100.0f);
            bullet.m_BulletScale = new Vector3(bullet.m_BulletScale.x * sizeModifier, bullet.m_BulletScale.y * sizeModifier, bullet.m_BulletScale.z);
            bullet.transform.localScale = bullet.m_BulletScale;
        }

        public void BulletExplosionRadius(BulletBase bullet, IBulletMovement movement)
        {
            if (bullet is not BulletBall) return;

            float explosionModifier = 1.0f + (m_Value / 100.0f);
            var explosion = bullet as BulletBall;
            
            explosion.m_ExplosionRadius *= explosionModifier;
        }

        public void BulletExplosionTime(BulletBase bullet, IBulletMovement movement)
        {
            if (bullet is not BulletBall) return;

            float explosionModifier = 1.0f + (m_Value / 100.0f);
            var explosion = bullet as BulletBall;
            explosion.m_ExplosionTime *= explosionModifier;
        }
    }
}
