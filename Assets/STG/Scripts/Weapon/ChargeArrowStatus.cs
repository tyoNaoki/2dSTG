using UnityEngine;
using Unity.STG.Utiles;

namespace App.BaseSystem.DataStores.ScriptableObjects.Status
{
    /// <summary>
    /// チャージ弾のステータス
    /// </summary>
    [CreateAssetMenu(menuName = "ScriptableObject/Data/BulletStatus/ChargeBulletData")]
    public class ChargeArrowStatus : BulletStatus
    {
        [Header("チャージ弾情報")]
        public MinMaxFloat Damage;

        public MinMaxFloat Radius;

        public MinMaxFloat Speed;

        public MinMaxFloat AreaOfEffectDistance;

        public float FullChargeDamageDecrese;
    }
}
