using System.Collections;
using System.Collections.Generic;
using Unity.STG.Weapon;
using UnityEngine;
using UnityEngine.Events;
using App.BaseSystem.DataStores.ScriptableObjects.Status;

namespace Unity.STG.Enemy
{
    public abstract class BossMovementBase : MonoBehaviour
    {
        public UnityAction OnFinish; // èIóπéûÇÃí ím
        public WeaponController UseWeapon { get; private set; }
        public Animator m_Animator { get; private set; }

        private void Awake()
        {
            WeaponDataStore weaponDataStore = FindObjectOfType<WeaponDataStore>();
            BulletManager bulletManager = FindObjectOfType<BulletManager>();
            UseWeapon = GetComponent<WeaponController>();

            if (!UseWeapon) return;

            UseWeapon.Initialize(
                weaponDataStore.FindWithId(UseWeapon.WeaponID),
                bulletManager.FindBulletStatusWithID(UseWeapon.BulletPrefab.ID)
                );

            UseWeapon.Owner = GetComponentInParent<BossController>().gameObject;
            m_Animator = UseWeapon.Owner.GetComponent<Animator>();
        }

        public virtual void OnStart() { }

        public virtual void OnUpdate() { }
    }
}
