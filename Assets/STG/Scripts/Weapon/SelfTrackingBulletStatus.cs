using UnityEngine;
using Unity.STG.Weapon;

namespace App.BaseSystem.DataStores.ScriptableObjects.Status
{
    /// <summary>
    /// 弾のステータス
    /// </summary>
    [CreateAssetMenu(menuName = "ScriptableObject/Data/BulletStatus/SelfTrackingBulletData")]
    public class SelfTrackingBulletStatus : BulletStatus
    {
        [Header("弾情報")]
        public Vector2 TrackingRadiusRange;

        public int MaxGenerateCount;

        public float GenerateTime;

        public override bool CanGenerate(BulletManager bulletManager)
        {
            return bulletManager.GetActiveBulletCount(Id) < MaxGenerateCount;
        }
    }
}
