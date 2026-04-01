using System.Collections.Generic;
using UnityEngine;

namespace App.BaseSystem.DataStores.ScriptableObjects.Status
{
    [CreateAssetMenu(menuName = "ScriptableObject/Data/Movement/SelfTrackingMovementData")]
    public class SelfTrackingMovementData : BaseMovementData
    {
        [Header("íeèÓïÒ")]
        public Vector2 TrackingRadiusRange;

        public float DetectionRadius;

        public LayerMask DetectionLayer;

        public float GenerateTime;
    }
}
