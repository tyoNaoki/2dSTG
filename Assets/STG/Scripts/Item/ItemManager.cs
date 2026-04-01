using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using App.BaseSystem.DataStores.ScriptableObjects.Status;

namespace Unity.STG.Item
{
    public class ItemManager : MonoBehaviour
    {
        private ShopDataStore m_DataBase;
        private Dictionary<ShopType,List<ItemData>> m_ShopItemLists;

        private void Awake()
        {
            m_ShopItemLists = new Dictionary<ShopType, List<ItemData>>();
            m_DataBase = FindObjectOfType<ShopDataStore>();
            m_ShopItemLists[ShopType.Weapon] = new List<ItemData>();
            m_ShopItemLists[ShopType.Accessory] = new List<ItemData>();
        }

        public List<ItemData> GetItemDatas(ShopType shopType)
        {
            foreach (var itemData in m_DataBase.DataBase.ItemList)
            {
                if (itemData.shopType == shopType)
                {
                    return itemData.ItemDatas;
                }
            }

            return null;
        }

        //ItemType‚Å’Ç‰Á‚·‚é
        public void AddShopItems(ITEMType type, ShopType shopType)
        {
            var itemDatas = GetItemDatas(shopType);

            foreach (var item in itemDatas)
            {
                if (item.itemType == type)
                {
                    AddShopItem(item,shopType);
                }
            }
        }

        //id‚Å’Ç‰Á‚·‚é
        public void AddShopItem(string id,ShopType shopType)
        {
            var itemDatas = GetItemDatas(shopType);

            ItemData addItem = null;

            foreach (var item in itemDatas)
            {
                if (item.Id == id)
                {
                    addItem = item;
                    break;
                }
            }

            AddShopItem(addItem,shopType);
        }

        public void AddShopItem(ItemData item,ShopType shopType)
        {
            if (item == null || m_ShopItemLists == null||m_ShopItemLists[shopType].Contains(item)) return;

            m_ShopItemLists[shopType].Add(item); 
        }

        public List<ItemData> GetShopItems(ShopType shopType)
        {
            if (!m_ShopItemLists.ContainsKey(shopType)) return null;

            return m_ShopItemLists[shopType];
        }

        public void RemoveShopItem(ITEMType type, string id, ShopType shopType)
        {
            var itemDatas = GetItemDatas(shopType);

            ItemData removeItem = null;

            foreach (var item in itemDatas)
            {
                if (item.itemType == type&&item.Id == id)
                {
                    removeItem = item;
                    break;
                }
            }

            RemoveItem(shopType,removeItem);
        }

        public void RemoveItem(ShopType shopType,ItemData item)
        {
            if (item == null || m_ShopItemLists == null ||!m_ShopItemLists[shopType].Contains(item)) return;

            item.Remove(m_ShopItemLists[shopType]);
        }
    }
}
