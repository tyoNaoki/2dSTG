using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.STG.Player;
using Unity.STG.Item;
using Unity.STG.Weapon;
using Unity.STG.Accessory;

namespace App.BaseSystem.DataStores.ScriptableObjects.Status
{

    /// <summary>
    /// shopのアクセサリー情報
    /// </summary>
    [CreateAssetMenu(fileName = "Data_AccessoryItem_", menuName = "ScriptableObject/Data/Shop/ItemData/Accessory")]
    public class AccessoryItemData : ItemData
    {
        
        public override void GetItem()
        {
            return;
        }

        public void GetItem(int index)
        {
            GameObject accessoryPrefab = Resources.Load<GameObject>("AccessoryItemPrefab");

            var accessoryItem = Instantiate(accessoryPrefab);
            
            var enhances = GetEnhancements();
            var accessory = accessoryItem.GetComponent<AccessoryItem>();
            accessory.Initialize(this);

            PlayerController.m_Player.AddAccessory(accessory, index);
        }
    }
}
