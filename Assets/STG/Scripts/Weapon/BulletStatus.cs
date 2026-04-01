using UnityEngine;
using System;
using System.Collections.Generic;
using Unity.STG.Weapon;
using UnityEngine.Events;

namespace App.BaseSystem.DataStores.ScriptableObjects.Status
{
    /// <summary>
    /// ’e‚ÌŠî‘bƒXƒe[ƒ^ƒX
    /// </summary>
    [CreateAssetMenu(menuName = "ScriptableObject/Data/BulletStatus/NomalBulletData")]
    public class BulletStatus : BaseData
    {
        [Header("Šî‘bî•ñ")]
        public float BulletDamage;

        public float BulletSpeed;

        public Vector3 BulletScale;

        public float ExplosionRadius;

        public float ExplosionTime;

        public float MaxLifeTime;

        public List<BaseMovementData> MovementStatus;

        public UnityAction<BulletBase,IBulletMovement> OnInitialize;

        public virtual bool CanGenerate(BulletManager bulletManager)
        {
            return true;
        }
    }
}
