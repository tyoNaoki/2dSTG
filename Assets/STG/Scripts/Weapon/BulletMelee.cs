using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using App.BaseSystem.DataStores.ScriptableObjects.Status;

namespace Unity.STG.Weapon
{
    public class BulletMelee : BulletBase
    {
        BulletBase m_BulletBase;

        BoxCollider2D m_Collider;

        public float MeleeTime;

        protected override void Awake()
        {
            base.Awake();

            m_BulletBase = GetComponent<BulletBase>();

            m_BulletBase.OnInitialize += OnInitialize;
        }

        new void OnInitialize(WeaponController controller,BulletStatus status)
        {
            m_Collider = GetComponent<BoxCollider2D>();

            SetSize(status.BulletScale);
            SetColliderActive(true);
            m_BulletBase.m_Animator.speed = 1 / MeleeTime;
        }

        public void SetSize(Vector3 size)
        {
            transform.localScale = size;
        }

        void SetColliderActive(bool IsEnable)
        {
            m_Collider.enabled = IsEnable;
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (CanTakeDamage(collision.gameObject))
            {
            }
        }
    }
}
