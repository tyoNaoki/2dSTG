using UnityEngine.Events;
using UnityEngine;

namespace Unity.STG.Item {

    public abstract class AccessoryEnhanceBase : EnhanceBase
    {
        public UnityAction OnInitialize;

        public void Initialize()
        {
            OnInitialize?.Invoke();
        }

        public override abstract void ApplyEffect();
        public override abstract void RemoveEffect();

    }
}
