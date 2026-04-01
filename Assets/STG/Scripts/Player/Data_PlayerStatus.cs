using UnityEngine;
using System.Collections.Generic;
using Unity.STG.Weapon;

namespace App.BaseSystem.DataStores.ScriptableObjects.Status
{
    /// <summary>
    /// ステータスを持つプレイヤー
    /// </summary>
    [CreateAssetMenu(menuName = "ScriptableObject/Data/PlayerStatus")]
    public class Data_PlayerStatus : BaseData
    {
        // インスペクターからのみ設定可能
        [SerializeField]
        private float maxHp = 1.0f;
        public float MaxHp => maxHp;

        [SerializeField]
        private float speed = 0.0f;
        public float Speed => speed;

        public readonly int MaxWeaponSlot = 5;
        public readonly int MaxAccessorySlot = 3;

        //最初の所持武器
        public List<WeaponController> StartingWeapons = new List<WeaponController>();

        //最初の所持アクセサリー
        [SerializeField]
        public List<AccessoryItemData> StartingAccessories;

        void OnValidate()
        {
            maxHp = (maxHp > 0.0f) ? maxHp : 1.0f;
            speed = (speed >= 0.0f) ? speed : 0.0f;
        }

    }

}