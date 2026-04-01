using Unity.STG.Item;
using UnityEngine;

namespace Unity.STG.Item
{
    public interface IEnhanceStatus
    {
        public void EnhanceApplyEffect(EnhanceStatusItem item, float value);
        public void EnhanceRemoveEffect(EnhanceStatusItem item);
    }

    public abstract class EnhanceStatusBase : ScriptableObject, IEnhanceStatus
    {
        public abstract void EnhanceApplyEffect(EnhanceStatusItem item, float value);
        public abstract void EnhanceRemoveEffect(EnhanceStatusItem item);
    }
}


