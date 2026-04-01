using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.STG.Player;
using App.BaseSystem.DataStores.ScriptableObjects.Status;
using Unity.STG.UI;
using System.Linq;

namespace Unity.STG.Item
{
    public enum ITEMType
    {
        GET,
        UP,
        HEAL
    }

    public enum ShopType
    {
        Accessory,
        Weapon
    }

    public class Shop
    {
        public string ShopName { get; set; }
        public ShopType m_ShopType { get; private set; }
        public ItemManager m_Manager { get; private set; }
        public ItemData[] CurrentItems { get; private set; }
        public bool IsFirst { get; set; }

        public virtual void Initialize(ShopType shopType,ItemManager manager,int selectItemSize)
        {
            m_ShopType = shopType;
            m_Manager = manager;
            CurrentItems = new ItemData[selectItemSize];
            IsFirst = true;
        }

        public bool CanBuyItem(int index)
        {
            if (CurrentItems.Length <= index) return false;

            var item = CurrentItems[index];

            if (!item||PlayerController.m_Player.CurrentGold < item.price) return false;

            return true;
        }

        public bool IsReplaceItem(int index)
        {
            var item = CurrentItems[index];

            return item.itemType == ITEMType.GET;
        }

        public virtual void BuyItem(int index,ShopManager shopManager)
        {
            if (CurrentItems.Length <= index)
            {
                return;
            }

            var item = CurrentItems[index];

            PlayerController.m_Player.PayGold(item.price);

            return;
        }

        public virtual void ReplaceItem(int itemIndex,int slot)
        {
            var item = CurrentItems[itemIndex];

            PlayerController.m_Player.PayGold(item.price);

            item.GetItem();
        }

        public List<ItemData> RemoveItem(int index)
        {
            var item = CurrentItems[index];
            return item.Remove(m_Manager.GetShopItems(m_ShopType));
        }

        public void UpdateShopItem(int index,ShopManager shopManager)
        {
            List<ItemData> removeItems = RemoveItem(index);

            for (int i = 0; i < CurrentItems.Length; i++)
            {
                if (CurrentItems[i] == null) continue;

                if (removeItems.Contains(CurrentItems[i]))
                {
                    UpdateItem(i);
                    shopManager.UpdateItemText(CurrentItems[i], i);
                }
            }
        }

        private void UpdateItem(int index)
        {
            var itemlist = new List<ItemData>(m_Manager.GetShopItems(m_ShopType));

            itemlist.RemoveAll(item => item != null && CurrentItems.Contains(item));

            if (itemlist == null || itemlist.Count == 0)
            {
                Debug.LogError(m_ShopType + " itemList is Empty ");
                CurrentItems[index] = null;
                return;
            }

            System.Random random = new System.Random();
            int randomIndex = random.Next(itemlist.Count);

            var item =  itemlist[randomIndex];
            CurrentItems[index] = item;
        }

        public void UpdateItems(int listSize,ShopManager shopManager)
        {
            var itemlist = m_Manager.GetShopItems(m_ShopType);

            if (itemlist == null || itemlist.Count == 0)
            {
                Debug.LogError(m_ShopType + " itemList is Empty ");
                return;
            }

            int selectCount = listSize;
            if (itemlist.Count < listSize) selectCount = itemlist.Count;

            System.Random random = new System.Random();
            var items = itemlist.OrderBy(x => random.Next()).Take(selectCount).ToList();

            for (int i = 0; i < listSize; i++)
            {
                if (i >= selectCount) {
                    CurrentItems[i] = null;
                    return;
                }

                CurrentItems[i] = items[i];
                shopManager.UpdateItemText(items[i], i);
            }
        }

        public void RemoveItem(ItemData data)
        {
            m_Manager.RemoveItem(m_ShopType, data);
        }
    }
}
