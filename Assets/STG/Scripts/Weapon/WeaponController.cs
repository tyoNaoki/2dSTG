using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using Unity.STG.Player;
using Unity.STG.Utiles;
using Unity.STG.Game;
using Unity.STG.Item;
using Unity.STG.Audio;
using App.BaseSystem.DataStores.ScriptableObjects.Status;

namespace Unity.STG.Weapon
{
    public enum WeaponShootType
    {
        Single,
        Automatic,
        Charge,
    }

    

    public class WeaponController : MonoBehaviour
    {
        public enum WeaponSoundType
        {
            Shoot,
            ChargeLoop
        }

        [System.Serializable]
        public struct WeaponSoundInfo
        {
            public WeaponSoundType soundType;
            public string SoundID;
        }

        public string WeaponID;
        public List<WeaponSoundInfo> SoundIDs;

        public BulletBase BulletPrefab;

        List<WeaponEnhancementBase> m_ActiveEnhancements = new List<WeaponEnhancementBase>();

        bool m_WantsToShot = false;
        bool m_IsShooting = false;

        float m_CurrentAmmo;
        float m_LastTimeShot = Mathf.NegativeInfinity;
        float m_CurrentTimeFinishReload = Mathf.NegativeInfinity;
        public float LastChargeTriggerTimestamp { get; private set; }
        public GameObject Owner { get; set; }
        public GameObject SourcePrefab { get; set; }
        public bool IsCharging { get; private set; }
        public bool IsDetectEnemy { get; private set; }
        public float CurrentAmmoRatio { get; private set; }
        public bool IsWeaponActive { get; private set; }
        public bool IsCooling { get; private set; }
        public bool IsReloading { get; private set; }
        public float CurrentCharge { get; private set; }
        public BulletBase.BulletMoveType CurrentBulletMoveType { get;set; }
        public BulletType CurrentBulletType { get; set; }
        public Collider2D[] m_DetectionEnemies { get; private set; }
        private BulletManager m_BulletManager;
        public WeaponStatus m_Status { get; set; }
        public BulletStatus m_BulletStatus { get; set; }

        private const float ChargeSoundInterval = 0.5f;
        private float m_CurrentSoundChargeTime;

        public void Initialize(WeaponStatus weaponStatus,BulletStatus bulletStatus)
        {
            //ステータス取得失敗
            if (weaponStatus == null || bulletStatus == null) Destroy(gameObject);
            //マスターデータの編集をふせぐためにコピー品を作る。
            m_Status = Instantiate(weaponStatus);
            m_BulletStatus = Instantiate(bulletStatus);

            m_CurrentAmmo = m_Status.MaxAmmo;
            CurrentBulletMoveType = m_Status.StartingBulletMoveType;
            CurrentBulletType = m_Status.StartingBulletType;

            foreach (WeaponEnhancementBase enhance in m_Status.StartingEnhancements)
            {
                AddEnhancement(enhance);
            }

            m_BulletManager = FindObjectOfType<BulletManager>();
            m_BulletManager.CreateWeaponBullet(bulletStatus.Id);

            if (m_Status.DetectionRadius >= 0.1f)
            {
                IsDetectEnemy = true;
            }
        }

        // Update is called once per frame
        void Update()
        {
            UpdateDetectEnemy();
            UpdateAmmo();
            UpdateCharge();
            PlayChargeSound();
        }

        void UpdateDetectEnemy()
        {
            if (IsDetectEnemy) {
                m_DetectionEnemies = GetDetectEnemies();
            }
        }

        void UpdateAmmo()
        {
            if (!m_Status.UseReload) return;

            if (m_Status.AutomaticReload)
            {
                if (CanAutomaticReload())
                {
                    AutomaticReloading();
                }
                else
                {
                    IsReloading = false;
                }
            }
            else if (!m_Status.AutomaticReload)
            {
                if (CanReload())
                {
                    if (IsReloading)
                    {
                        Reloading();
                    }
                    else
                    {
                        StartReload();
                    }
                }
                else
                {
                    IsReloading = false;
                }
            }
            

            //現在の表示弾薬割合
            {
                CurrentAmmoRatio = m_CurrentAmmo / m_Status.MaxAmmo;
            }
        }

        void UpdateCharge()
        {
            if (IsCharging)
            {
                if (CurrentCharge < 1f)
                {
                    float chargeLeft = 1f - CurrentCharge;

                    // Calculate how much charge ratio to add this frame
                    float chargeAdded = 0f;
                    if (m_Status.MaxChargeDuration <= 0f)
                    {
                        chargeAdded = chargeLeft;
                    }
                    else
                    {
                        chargeAdded = (1f / m_Status.MaxChargeDuration) * Time.deltaTime;
                    }

                    chargeAdded = Mathf.Clamp(chargeAdded, 0f, chargeLeft);

                    //弾薬を消費するかどうか
                    if (m_Status.UseAmmoDuringCharge)
                    {
                        // See if we can actually add this charge
                        float ammoThisChargeWouldRequire = chargeAdded * m_Status.AmmoUsageRateWhileCharging;
                        if (ammoThisChargeWouldRequire <= m_CurrentAmmo)
                        {
                            // Use ammo based on charge added
                            UseAmmo(ammoThisChargeWouldRequire);

                            // set current charge ratio
                            CurrentCharge = Mathf.Clamp01(CurrentCharge + chargeAdded);
                        }
                    }
                    else
                    {
                        // If not consuming ammo, just update charge directly
                        CurrentCharge = Mathf.Clamp01(CurrentCharge + chargeAdded);
                    }
                }
            }
        }

        void PlayChargeSound()
        {
            if (IsCharging&&!m_IsShooting)
            {
                if (m_CurrentSoundChargeTime < 0.0f)
                { 
                    AudioManager.Instance.PlaySound(GetSoundID(WeaponSoundType.ChargeLoop),Owner.transform.position,1.0f,1.0f,0.1f);
                    m_CurrentSoundChargeTime = ChargeSoundInterval;
                }

                m_CurrentSoundChargeTime -= Time.deltaTime;
            }
            else
            {
                m_CurrentSoundChargeTime = 0.0f;
            }
        }

        public void UseAmmo(float amount)
        {
            m_CurrentAmmo = Mathf.Clamp(m_CurrentAmmo - amount, 0f, m_Status.MaxAmmo);
            m_LastTimeShot = Time.time;
        }

        void StartReload()
        {
            m_CurrentTimeFinishReload = m_Status.MaxAmmo * m_Status.AmmoReloadRate - Time.deltaTime;
            IsReloading = true;
        }

        void Reloading()
        {
            if (0.0f < m_CurrentTimeFinishReload)
            {
                m_CurrentAmmo +=  Time.deltaTime/m_Status.AmmoReloadRate;
                m_CurrentAmmo = Mathf.Clamp(m_CurrentAmmo, 0, m_Status.MaxAmmo);
                m_CurrentTimeFinishReload -= Time.deltaTime;
            }
            else
            {
                m_CurrentAmmo = m_Status.MaxAmmo;
            }
        }

        public bool HandleShootInputs(bool inputDown,bool inputHeld,bool inputUp,bool auto = false)
        {
            
            switch (m_Status.ShootType)
            {
                case WeaponShootType.Single:
                    if (inputDown||auto)
                    {
                        return TryShoot();
                    }

                    return false;

                case WeaponShootType.Automatic:
                    if (inputHeld||auto)
                    {
                        return TryShoot();
                    }

                    return false;

                case WeaponShootType.Charge:
                    if (inputDown||auto)
                    {
                        TryBeginCharge();
                    }

                    // Check if we released charge or if the weapon shoot autmatically when it's fully charged
                    if (inputUp || (m_Status.AutomaticReleaseOnCharged && CurrentCharge >= 1f))
                    {
                        return TryReleaseCharge();
                    }

                    return false;

                default:
                    return false;
            }
        }

        public bool TryShoot()
        {
            if (!CanShoot()) return false;

            HandleShoot();

            return true;
        }

        bool TryBeginCharge()
        {
            // チャージが始まる条件を満たすか確認
            if (CanCharge())
            {
                Charging();
                return true;
            }

            return false;
        }

        bool TryReleaseCharge()
        {
            // チャージ中かどうか確認
            if (IsCharging && !m_IsShooting)
            {
                //射撃
                HandleShoot();
                return true;
            }

            return false;
        }

        void HandleShoot()
        {
            m_IsShooting = true;

            //一度に何発発射するか
            int shootBulletsPerShotFinal = m_Status.BulletsPerShot;

            bool isFullCharge = m_Status.ShootType == WeaponShootType.Charge && CurrentCharge >= 1f;

            int shootBurstShotCount = m_Status.BurstShotCount;

            StartCoroutine(OnShoot(shootBulletsPerShotFinal,shootBurstShotCount));

            return;
        }

        IEnumerator OnShoot(int shootBulletsPerShotFinal,int shootBurstShotCount)
        {
            for (int j = 0; j < shootBurstShotCount; j++)
            {
                for (int i = 0; i < shootBulletsPerShotFinal; i++)
                {
                    if (!m_BulletStatus.CanGenerate(m_BulletManager)) break;

                    Vector3 direction = CalculateShootDirection();

                    // 弾の角度を計算
                    float baseAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90.0f + i % 2;

                    // 弾を指定した角度で拡散させる
                    float angle = baseAngle + m_Status.BulletSpreadAngle * (i - (shootBulletsPerShotFinal - 1) / 2.0f);

                    Vector3 shotPosition = GetBulletShotPosition(angle);

                    if (m_Status.shotEffectPrefab)
                    {
                        var shotEffect = Instantiate(m_Status.shotEffectPrefab, shotPosition, Quaternion.Euler(new Vector3(0, 0, angle)));
                        var renderer = shotEffect.GetComponent<SpriteRenderer>();
                        shotEffect.transform.localScale = m_Status.shotEffect.size;
                        renderer.color = m_Status.shotEffect.color;

                        Destroy(shotEffect,0.1f);
                    }

                    BulletBase newBullet = m_BulletManager.SpawnBullet(
                        BulletPrefab.ID,
                        shotPosition,
                        Quaternion.Euler(new Vector3(0, 0, angle))
                        );

                    if (newBullet != null)
                    {
                        newBullet.Initialize(this, m_BulletStatus);
                    }
                    else
                    {
                        Debug.LogError(this.gameObject + " Bullet is Create Falled");
                    }

                }

                //発射音再生
                string soundID = GetSoundID(WeaponSoundType.Shoot);
                if(soundID!=null)
                {
                    AudioManager.Instance.PlaySound(soundID,Owner.transform.position,1.0f);
                }

                //バーストなら
                if (shootBurstShotCount > 1)
                {
                    // バースト間隔を待つ
                    yield return new WaitForSeconds(m_Status.BurstDelayTime);
                }
            }

            ShootFinish();
        }

        void ShootFinish()
        {
            if (m_Status.UseReload && !m_Status.UseAmmoDuringCharge)
            {
                m_CurrentAmmo -= 1f;
            }

            if (m_Status.ShootType == WeaponShootType.Charge) {
                // 現在の充電量をリセット
                CurrentCharge = 0f;
                IsCharging = false;
            }

            m_LastTimeShot = Time.time;
            m_IsShooting = false;
        }
        Vector3 CalculateShootDirection()
        {
            if (Owner.CompareTag("Player"))
            {
                // プレイヤーの場合、マウス位置に基づく
                return (Camera.main.ScreenToWorldPoint(PlayerController.MousePosition) - Owner.transform.position).normalized;
            }
            else
            {
                // 敵の場合、プレイヤーに向けた方向
                return (PlayerController.m_Player.transform.position - Owner.transform.position).normalized;
            }
        }


        public List<WeaponEnhancementBase> GetAllEnhancement()
        {
            return m_ActiveEnhancements;
        }

        public void AddEnhancement(EnhanceBase enhancePrefab)
        {
            var enhanceInstance = Instantiate<EnhanceBase>(enhancePrefab) as WeaponEnhancementBase;
            enhanceInstance.Initialize(this);
            enhanceInstance.enhancementPrefab = enhancePrefab.gameObject;
            m_ActiveEnhancements.Add(enhanceInstance);
        }

        public bool RemoveEnhancement(EnhanceBase enhancePrefab)
        {
            foreach (var enhance in m_ActiveEnhancements)
            {
                if (enhance.enhancementPrefab == enhancePrefab) {
                    m_ActiveEnhancements.Remove(enhance);
                    return true;
                }
            }

            return false;
        }

        private bool CanShoot()
        {
            return !(m_Status.UseReload && m_CurrentAmmo < 1f ||
                m_LastTimeShot + m_Status.DelayBetweenShots >= Time.time ||
                m_IsShooting ||
                IsDetectEnemy && m_DetectionEnemies == null);
        }

        private bool CanAutomaticReload()
        {
            return (m_LastTimeShot + m_Status.AmmoReloadDelay < Time.time &&
                    m_CurrentAmmo < m_Status.MaxAmmo &&
                    !IsCharging);
        }

        private void AutomaticReloading()
        {
            // reloads weapon over time
            m_CurrentAmmo += m_Status.AmmoReloadRate * Time.deltaTime;

            // limits ammo to max value
            m_CurrentAmmo = Mathf.Clamp(m_CurrentAmmo, 0, m_Status.MaxAmmo);

            IsReloading = true;
        }

        private bool CanReload()
        {
            return (!m_IsShooting && m_Status.UseReload &&
                m_LastTimeShot + m_Status.AmmoReloadDelay < Time.time &&
                m_CurrentAmmo < m_Status.MaxAmmo);
        }

        private bool CanCharge()
        {
            return (!IsCharging &&
                m_CurrentAmmo >= m_Status.AmmoUsedOnStartCharge &&
                Mathf.FloorToInt((m_CurrentAmmo - m_Status.AmmoUsedOnStartCharge) * m_Status.BulletsPerShot) > 0 &&
                m_LastTimeShot + m_Status.DelayBetweenShots < Time.time &&
                !m_IsShooting);
        }

        private void Charging()
        {
            if (m_Status.UseAmmoDuringCharge)
            {
                // 弾薬を消費する場合
                UseAmmo(m_Status.AmmoUsedOnStartCharge);
            }
            // チャージを始めた時間を更新
            LastChargeTriggerTimestamp = Time.time;
            IsCharging = true;
        }

        private Vector3 GetBulletShotPosition(float angle)
        {
            float radians = angle * Mathf.Deg2Rad;
            float cos = Mathf.Cos(radians);
            float sin = Mathf.Sin(radians);

            return Owner.transform.position +
                            new Vector3(
                            m_Status.ShotCorrectPosition.x * cos - m_Status.ShotCorrectPosition.y * sin,
                            m_Status.ShotCorrectPosition.x * sin + m_Status.ShotCorrectPosition.y * cos,
                            0
                            );
        }

        private Collider2D[] GetDetectEnemies()
        {
            return Physics2D.OverlapCircleAll(
                    Owner.gameObject.transform.position,
                    m_Status.DetectionRadius,
                    m_Status.DetectionLayerMask);
        }

        public void Finitialize()
        {
            foreach (var enhance in m_ActiveEnhancements)
            {
                enhance.RemoveEffect();
            }

            m_BulletManager.RemoveWeaponBullet(BulletPrefab.ID);

            ItemManager manager = FindObjectOfType<ItemManager>();

            if (!manager) return;

            manager.AddShopItem("Get"+ WeaponID, ShopType.Weapon);

            var items = manager.GetShopItems(ShopType.Weapon);

            for (int i = items.Count - 1; i >= 0; i--)
            {
                var item = items[i];

                if (item.itemType == ITEMType.UP)
                {
                    var weaponItem = item as WeaponItemData;

                    if (weaponItem != null && weaponItem.weaponID == WeaponID)
                    {
                        manager.RemoveItem(ShopType.Weapon, weaponItem);
                    }
                }
            }
        }

        //(1.0~0.0f)の値で返す
        public float CalcNextShotCoolTime()
        {
            float timeDiff =  (m_LastTimeShot + m_Status.DelayBetweenShots) - Time.time;

            if (timeDiff < 0.0f)
            {
                return 0.0f;
            }

            return timeDiff / m_Status.DelayBetweenShots;
        }

        string GetSoundID(WeaponSoundType weaponSoundType)
        {
            foreach (WeaponSoundInfo soundInfo in SoundIDs)
            {
                if (soundInfo.soundType == weaponSoundType)
                {
                    return soundInfo.SoundID;
                }
            }

            return null;
        }
    }
}
