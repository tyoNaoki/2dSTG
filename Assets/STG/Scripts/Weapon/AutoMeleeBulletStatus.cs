using UnityEngine;
using Unity.STG.Weapon;

namespace App.BaseSystem.DataStores.ScriptableObjects.Status
{
    /// <summary>
    /// 近接弾のステータス
    /// </summary>
    [CreateAssetMenu(menuName = "ScriptableObject/Data/BulletStatus/AutoMeleeBulletData")]
    public class AutoMeleeBulletStatus : BulletStatus
    {
        [Header("近接情報")]
        public Vector3 MeleeSize = new Vector3();

        public AutoMeleeType MeleeType;
    }
}
