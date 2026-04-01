using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace App.BaseSystem.DataStores.ScriptableObjects.Status
{
    [CreateAssetMenu(menuName = "ScriptableObject/Data/BossStatus/BossEnemyHomingShotStatus")]
    public class BossEnemyHomingShotStatus : ScriptableObject
    {
        [Header("BossHomingShotInfo")]
        public int AttackCount;

        public float MoveTime;

        public float MoveRadius;
    }
}
