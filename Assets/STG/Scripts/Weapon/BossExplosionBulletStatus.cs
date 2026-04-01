using UnityEngine;
using Unity.STG.Utiles;

namespace App.BaseSystem.DataStores.ScriptableObjects.Status
{
    /// <summary>
    /// ボスの爆発弾のステータス
    /// </summary>
    [CreateAssetMenu(menuName = "ScriptableObject/Data/BulletStatus/BossExplosionBulletStatus")]
    public class BossExplosionBulletStatus : BulletStatus
    {
        [Header("爆発弾情報")]
        public float StartExplosionTime;
    }
}
