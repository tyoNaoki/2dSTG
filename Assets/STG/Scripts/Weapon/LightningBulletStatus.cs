using UnityEngine;
using Unity.STG.Utiles;

namespace App.BaseSystem.DataStores.ScriptableObjects.Status
{
    /// <summary>
    /// 電撃弾のステータス
    /// </summary>
    [CreateAssetMenu(menuName = "ScriptableObject/Data/BulletStatus/LightningBulletData")]
    public class LightningBulletStatus : BulletStatus
    {
        [Header("電撃弾情報")]
        public float DetectionRadius;

        public LayerMask DetectionLayer;

        public GameObject LightningEffectPrefab;

        public float ChainDamage;

        public float MaxChainDamage;

        public bool CanTakeDamageDebuff;

        public float DamageDebuffDuration;

        public float TakeDamagePercentage;

        public int ChainEnemyMaxCount;
    }
}
