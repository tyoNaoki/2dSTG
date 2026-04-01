using UnityEngine;
using Unity.STG.Weapon;

namespace App.BaseSystem.DataStores.ScriptableObjects.Status
{
    [CreateAssetMenu(menuName = "ScriptableObject/Data/BossStatus/BossExplosionMovementStatus")]
    public class BossExplosionMovementStatus : ScriptableObject
    {
        [Header("BossExplosionAttackInfo")]
        public int AttackCount;

        public float ActionTime;
    }
}
