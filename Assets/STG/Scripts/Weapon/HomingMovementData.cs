using UnityEngine;
using System;
using Unity.STG.Utiles;
using Unity.STG.Weapon;

namespace App.BaseSystem.DataStores.ScriptableObjects.Status
{
    [CreateAssetMenu(menuName = "ScriptableObject/Data/Movement/HomingMovementData")]
    public class HomingMovementData : BaseMovementData
    {
        [Header("í«ê’íeèÓïÒ")]
        //âΩïbà»ì‡Ç…ñΩíÜÇ∑ÇÈÇ©
        public float FinishHitTime;

        public MinMaxVector3 InitVelocityRange;

    }
}
