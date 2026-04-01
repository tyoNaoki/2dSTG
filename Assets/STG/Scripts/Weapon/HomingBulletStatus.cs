using UnityEngine;
using Unity.STG.Utiles;

namespace App.BaseSystem.DataStores.ScriptableObjects.Status
{
    /// <summary>
    /// ホーミング弾のステータス
    /// </summary>
    [CreateAssetMenu(menuName = "ScriptableObject/Data/BulletStatus/HomingBulletData")]
    public class HomingBulletStatus : BulletStatus
    {
        [Header("ホーミング弾情報")]
        public float FinishHitTime;

        public MinMaxVector3 InitVelocityRange;
    }
}
