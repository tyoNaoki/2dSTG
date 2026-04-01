using UnityEngine;

namespace Unity.STG.Item
{
    public abstract class EnhanceBase : MonoBehaviour
    {
        [Header("AccessoryEnhance Information")]
        public string EnhanceName;

        public GameObject enhancementPrefab { get; set; }

        public abstract void ApplyEffect();
        public abstract void RemoveEffect();
    }
}
