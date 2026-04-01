using System;
using System.Collections.Generic;
using UnityEngine;
using App.BaseSystem.DataStores.ScriptableObjects.Status;
using System.Linq;
using Unity.STG.Player;
using Unity.STG.UI;

namespace Unity.STG.Item
{
    public class WeaponShop : Shop
    {
        public override void Initialize(ShopType shopType, ItemManager manager,int selectItemSize)
        {
            //取得系のアイテム追加
            manager.AddShopItems(ITEMType.GET,shopType);

            var weapons = PlayerController.m_Player.GetComponent<WeaponManager>().GetAllWeapon();

            for (int i = 0; i < weapons.Length; i++)
            {
                if (weapons[i] == null) continue;

                UnlockItems(weapons[i].WeaponID,shopType,manager);

                //すでに所持している武器の取得系アイテムは削除
                manager.RemoveShopItem(ITEMType.GET,"Get"+ weapons[i].WeaponID,shopType);
            }

            base.Initialize(shopType,manager,selectItemSize);
        }

        public override void BuyItem(int index,ShopManager shopManager)
        {
            base.BuyItem(index,shopManager);

            var item = CurrentItems[index];
            var weaponItem = item as WeaponItemData;

            //取得処理
            if (weaponItem.itemType == ITEMType.GET)
            {
                int slot = shopManager.GetReplaseItemSlot();
                weaponItem.GetItem(slot);

                //取得系は対応武器のIDでアンロック
                UnlockItems(weaponItem.weaponID, m_ShopType, m_Manager);
            }
            else
            {
                weaponItem.GetItem();
                //IDを使って次の強化アイテムをアンロック
                UnlockItems(weaponItem.Id, m_ShopType, m_Manager);
            }

            return;
        }

        public void UnlockItems(string tag,ShopType shopType,ItemManager manager)
        {
            var list = manager.GetItemDatas(shopType);
            foreach (var item in list)
            {
                var weaponItemData = item as WeaponItemData;

                manager.AddShopItem(weaponItemData.Unlock(tag), shopType);
            }
        }
    }
}
