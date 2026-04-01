using UnityEngine;
using UnityEngine.Events;
using Unity.STG.Player;
using Unity.STG.Weapon;

namespace Unity.STG.Item
{
    public abstract class WeaponEnhancementBase  : EnhanceBase
    {
        public UnityAction OnInitialize;

        //ã≠âªå≥ÇÃïêäÌ
        public WeaponController enhanceWeapon { get; private set; }

        public void Initialize(WeaponController weapon)
        {
            enhanceWeapon = weapon;
            OnInitialize?.Invoke();
        }

        public override abstract void ApplyEffect();
        public override abstract void RemoveEffect();
    }
}
