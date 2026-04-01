using UnityEngine;
using Unity.STG.Weapon;

namespace App.BaseSystem.DataStores.ScriptableObjects.Status
{
    [CreateAssetMenu(menuName = "ScriptableObject/Data/Movement/ExplosionMovementData")]
    public class ExplosionMovementData : BaseMovementData
    {
        [Header("”š”­’eî•ñ")]
        public GrenadeType grenadeType;

        public float StartExplosionTime;
    }
}
