using UnityEngine;
using System.Collections.Generic;
using Unity.STG.Weapon;
using Unity.STG.Item;
using Unity.STG.Utiles;

namespace App.BaseSystem.DataStores.ScriptableObjects.Status
{
    

    /// <summary>
    /// 武器ステータス
    /// </summary>
    [CreateAssetMenu(menuName = "ScriptableObject/Data/WeaponStatus")]
    public class 
        WeaponStatus : BaseData
    {
        [System.Serializable]
        public struct ShotEffectInfo
        {
            public Vector3 size;
            public Color color;
        }

        [Header("基礎情報")]
        [SerializeField]
        public WeaponController prefab;

        [SerializeField]
        public GameObject shotEffectPrefab;

        [SerializeField]
        public ShotEffectInfo shotEffect;

        [SerializeField]
        private Sprite weaponIcon;
        public Sprite WeaponIcon => weaponIcon;

        [SerializeField]
        private string WeaponDescription;
        public string weaponDescription => WeaponDescription;

        [SerializeField]
        private WeaponSlotType SlotType;
        public WeaponSlotType slotType => SlotType;

        [Header("射撃タイプ")]
        public WeaponShootType ShootType;

        public BulletBase.BulletMoveType StartingBulletMoveType;

        public BulletType StartingBulletType;

        [Header("強化効果")]
        public List<WeaponEnhancementBase> StartingEnhancements = new List<WeaponEnhancementBase>();

        [Header("射撃パラメータ")]
        public Vector3 ShotCorrectPosition = new Vector3();

        [Tooltip("射撃間隔")]
        public float DelayBetweenShots = 0.5f;

        [Tooltip("二発目以降の弾の発射角度")]
        public float BulletSpreadAngle  = 0f;

        [Tooltip("一度の射撃で弾が何発でるか")]
        public int BulletsPerShot = 1;

        [Tooltip("自動リロード(射撃していない間、弾が自動的にリロードされる")]
        public bool AutomaticReload  = true;

        [Tooltip("リロードが必要な武器か(false時、弾が無限武器として扱われる)")]
        public bool UseReload = false;

        [Tooltip("弾一発ごとのリロードにかかる時間")]
        public float AmmoReloadRate = 1f;

        [Tooltip("最初のリロードに入るまでの時間")]
        public float AmmoReloadDelay = 2f;

        [Tooltip("最大弾数")]
        public int MaxAmmo = 8;

        [Header("バースト射撃専用パラメータ")]
        [Tooltip("1射ごとにかかる時間")]
        public float BurstDelayTime = 0.5f;

        [Tooltip("何回バースト射撃するか")]
        public int BurstShotCount = 1;

        [Header("チャージ射撃専用")]
        [Tooltip("チャージがマックスになった時、自動で放たれるかどうか")]
        public bool AutomaticReleaseOnCharged = false;

        [Tooltip("最大チャージにかかる時間")]
        public float MaxChargeDuration = 2f;

        [Tooltip("チャージに弾薬消費するか")]
        public bool UseAmmoDuringCharge = false;

        [Tooltip("Initial ammo used when starting to charge")]
        public float AmmoUsedOnStartCharge = 1f;

        [Tooltip("Additional ammo used when charge reaches its maximum")]
        public float AmmoUsageRateWhileCharging = 1f;

        public int FullChageBurstShotCount = 0;

        public MinMaxFloat ChargeBulletDamageRange;

        public MinMaxFloat ChargeBulletSpeedRange;

        [Header("敵検知用武器パラメータ")]
        public float DetectionRadius = 0.0f;

        public LayerMask DetectionLayerMask;
    }
}
