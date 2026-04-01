using UnityEngine;
using Unity.STG.Utiles;
using Unity.STG.Weapon;

namespace App.BaseSystem.DataStores.ScriptableObjects.Status
{
    [CreateAssetMenu(menuName = "ScriptableObject/Data/Movement/ChargeMovementData")]
    public class ChargeMovementData : BaseMovementData
    {
        [Header("ƒ`ƒƒ[ƒW’eî•ñ")]
        public MinMaxFloat Damage;

        public MinMaxFloat Radius;

        public MinMaxFloat Speed;

        public MinMaxFloat AreaOfEffectDistance;

        public float FullChargeDamageDecrese;
    }
}
