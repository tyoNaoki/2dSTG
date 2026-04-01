using UnityEngine;

namespace App.BaseSystem.DataStores.ScriptableObjects.Status
{
    /// <summary>
    /// 反射弾のステータス
    /// </summary>
    [CreateAssetMenu(menuName = "ScriptableObject/Data/BulletStatus/ReflectionBulletData")]
    public class ReflectionBulletStatus : BulletStatus
    {
        [Header("反射弾情報")]
        public int ReflectionMaxCount;
    }
}
