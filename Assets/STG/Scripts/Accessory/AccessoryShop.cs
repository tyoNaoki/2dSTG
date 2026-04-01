using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using App.BaseSystem.DataStores.ScriptableObjects.Status;
using System.Linq;
using Unity.STG.Player;
using Unity.STG.UI;

namespace Unity.STG.Item
{
    public class AccessoryShop : Shop
    {
        public override void Initialize(ShopType shopType, ItemManager manager, int selectItemSize)
        {
            //取得系のアイテム追加
            manager.AddShopItems(ITEMType.GET, shopType);

            var accessories = PlayerController.m_Player.GetComponent<PlayerController>().GetAllAccessory();

            for (int i = 0; i < accessories.Count; i++)
            {
                if (accessories[i] == null) continue;

                //すでに所持しているアクセサリーの取得系アイテムは削除
                manager.RemoveShopItem(ITEMType.GET, accessories[i].itemData.Id, shopType);
            }

            base.Initialize(shopType, manager, selectItemSize);
        }

        public override void BuyItem(int index,ShopManager shopManager)
        {
            base.BuyItem(index, shopManager);

            var accessory = CurrentItems[index] as AccessoryItemData;

            //取得処理
            if (accessory.itemType == ITEMType.GET)
            {
                accessory.GetItem(shopManager.GetReplaseItemSlot());
            }
            else
            {
                //accessory.GetItem();
            }

            return;
        }

    }
}
