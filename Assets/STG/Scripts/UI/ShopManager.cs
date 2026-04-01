using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using App.BaseSystem.DataStores.ScriptableObjects.Status;
using UnityEngine.UI;
using Unity.STG.Item;
using Unity.STG.Player;
using Unity.STG.Audio;
using Unity.STG.Game;

namespace Unity.STG.UI
{
    public enum ShopMenuState
    {
        TopMenu,
        WeaponMenu,
        AccessoryMenu,
        ReplaceItemMenu
    }

    [System.Serializable]
    public struct MenuText
    {
        public List<string>texts;
    }

    public class ShopManager : MonoBehaviour
    {
        private BreakTimeShopHUD m_BreakTimeHUD;
        private ItemManager m_ItemManager;

        private ShopMenuState m_CurrentMenuState = ShopMenuState.TopMenu;

        public MenuText TopMenuTexts;
        public int SelectItemSize;
        public Color CanBuyColor;
        public Color NotBuyColor;

        private Shop m_CurrentShop;
        private Dictionary<ShopType, Shop> m_Shops;
        private Dictionary<ShopType, List<GameObject>> m_ItemButtons;
        private WeaponDataStore weaponDataStore;

        private int m_SelectReplaseItemIndex;
        public bool IsSelectingReplaceItem;

        // Start is called before the first frame update
        void Start()
        {
            m_Shops = new Dictionary<ShopType, Shop>();
            m_BreakTimeHUD = GetComponent<BreakTimeShopHUD>();
            m_ItemManager = GetComponent<ItemManager>();

            var accessoryShop = new AccessoryShop();
            accessoryShop.Initialize(ShopType.Accessory, m_ItemManager, SelectItemSize);
            var weaponShop = new WeaponShop();
            weaponShop.Initialize(ShopType.Weapon, m_ItemManager, SelectItemSize);

            m_Shops[ShopType.Accessory] = accessoryShop;
            m_Shops[ShopType.Weapon] = weaponShop;

            weaponDataStore = FindAnyObjectByType<WeaponDataStore>();

            IsSelectingReplaceItem = false;
        }

        public void OpenShopMenu()
        {
            AudioManager.Instance.PlayUISound("MenuOpen");
            ChangeMenuState(ShopMenuState.TopMenu);
        }

        public void StartTopMenu()
        {
            for (int i = 0; i < 3; i++)
            {
                m_BreakTimeHUD.UpdateButtonNameText(i, "");
                m_BreakTimeHUD.UpdateButtonText(i, TopMenuTexts.texts[i]);
                m_BreakTimeHUD.UpdateButtonPriceText(i,"");
                m_BreakTimeHUD.UpdateButtonItemIcon(i,null);
            }

            m_BreakTimeHUD.SetActiveRecallAndReturnButton(false);
        }

        public void StartWeaponMenu()
        {
            m_CurrentShop = m_Shops[ShopType.Weapon];

            m_BreakTimeHUD.SetActiveRecallAndReturnButton(true);

            //最初の買い物の場合のみアイテムを全て更新
            if (m_CurrentShop.IsFirst)
            {
                m_CurrentShop.UpdateItems(SelectItemSize,this);
            }

            for (int i = 0; i < SelectItemSize; i++)
            {
                UpdateItemText(m_CurrentShop.CurrentItems[i], i);
            }

            UpdatePriceColors();

            m_CurrentShop.IsFirst = false;
        }

        public void StartAccessoryMenu()
        {
            m_CurrentShop = m_Shops[ShopType.Accessory];

            m_BreakTimeHUD.SetActiveRecallAndReturnButton(true);

            //最初の買い物の場合のみアイテムを全て更新
            if (m_CurrentShop.IsFirst)
            {
                m_CurrentShop.UpdateItems(SelectItemSize,this);
            }

            for (int i = 0; i < SelectItemSize; i++)
            {
                UpdateItemText(m_CurrentShop.CurrentItems[i], i);
            }

            UpdatePriceColors();

            m_CurrentShop.IsFirst = false;
        }

        public void OnRecallButtonClick()
        {
            if (m_CurrentMenuState == ShopMenuState.TopMenu||m_CurrentMenuState == ShopMenuState.ReplaceItemMenu) return;

            m_CurrentShop.UpdateItems(SelectItemSize,this);
        }

        public void OnTopButtonClick()
        {

            if (m_CurrentMenuState == ShopMenuState.TopMenu)
            {
                AudioManager.Instance.PlayUISound("MenuConfirm");
                ChangeMenuState(ShopMenuState.WeaponMenu);
                return;
            }

            BuyItem(0);
        }

        public void OnCenterButtonClick()
        {
            if (m_CurrentMenuState == ShopMenuState.TopMenu)
            {
                AudioManager.Instance.PlayUISound("MenuConfirm");
                ChangeMenuState(ShopMenuState.AccessoryMenu);
                return;
            }

            BuyItem(1);
        }

        public void OnBottomButtonClick()
        {
            if (m_CurrentMenuState == ShopMenuState.TopMenu)
            {
                foreach (var shop in m_Shops)
                {
                    shop.Value.IsFirst = true;
                }

                m_CurrentShop = null;
                AudioManager.Instance.PlayUISound("MenuClose");
                m_BreakTimeHUD.FinishBreakTime();
                return;
            }

            BuyItem(2);
        }

        public void OnReturnButtonClick()
        {
            if (m_CurrentMenuState == ShopMenuState.TopMenu)
            {
                return;
            }

            AudioManager.Instance.PlayUISound("MenuCancel01");
            ChangeMenuState(ShopMenuState.TopMenu);
        }

        private bool CanBuy(int index)
        {
            return m_CurrentMenuState != ShopMenuState.ReplaceItemMenu && m_CurrentShop.CanBuyItem(index);
        }

        private void BuyItem(int index)
        {
            //購入可能か
            if (!CanBuy(index))
            {
                AudioManager.Instance.PlayUISound("BuyFaild");
                return;
            }

            //所持しているアイテムと交換する必要のあるアイテムか
            if (m_CurrentShop.IsReplaceItem(index))
            {
                //交換スタート
                ShopMenuState preState = m_CurrentMenuState;
                ChangeMenuState(ShopMenuState.ReplaceItemMenu);
                IsSelectingReplaceItem = true;
                StartCoroutine(SelectReplaceItem(index,preState));
                return;
            }

            m_CurrentShop.BuyItem(index,this);

            m_CurrentShop.UpdateShopItem(index,this);

            UpdatePriceColors();
        }

        public void UpdateItemText(ItemData item, int index)
        {
            if (item != null && m_BreakTimeHUD.ButtonList.Count > index)
            {
                m_BreakTimeHUD.UpdateButtonNameText(index, item.Name + " Lv " + (item.itemLevel != 0 ? item.itemLevel : "Max"));
                m_BreakTimeHUD.UpdateButtonText(index, item.itemDescription);
                m_BreakTimeHUD.UpdateButtonPriceText(index, item.price.ToString() + "G");
                m_BreakTimeHUD.UpdateButtonItemIcon(index, item.itemIcon);
            }
            else
            {//他にアイテムがなければ、代わりにNoneを設定
                m_BreakTimeHUD.UpdateButtonNameText(index, "");
                m_BreakTimeHUD.UpdateButtonText(index, "EMPTY");
                m_BreakTimeHUD.UpdateButtonPriceText(index,"");
                m_BreakTimeHUD.UpdateButtonItemIcon(index,null);
            }
        }

        public void UpdatePriceColors()
        {
            float gold = PlayerController.m_Player.CurrentGold;

            for (int i = 0; i < m_CurrentShop.CurrentItems.Length; i++)
            {
                var item = m_CurrentShop.CurrentItems[i];

                if (!item) continue;

                Color priceColor = gold >= item.price ? CanBuyColor : NotBuyColor;

                m_BreakTimeHUD.UpdateButtonPriceColor(i,priceColor);
            }
        }

        private void ChangeMenuState(ShopMenuState newState)
        {
            
            switch (newState)
            {
                case ShopMenuState.TopMenu:
                    StartTopMenu();
                    break;
                case ShopMenuState.WeaponMenu:
                    StartWeaponMenu();
                    break;
                case ShopMenuState.AccessoryMenu:
                    StartAccessoryMenu();
                    break;
                case ShopMenuState.ReplaceItemMenu:
                    break;
            }

            m_CurrentMenuState = newState;
        }

        public IEnumerator SelectReplaceItem(int buyItemIndex,ShopMenuState state)
        {
            m_SelectReplaseItemIndex = -1;

            var infoBar = GetComponentInParent<PlayerInfoBar>();

            if (m_CurrentShop.m_ShopType == ShopType.Accessory)
            {
                infoBar.ViewCurrentAccessoryInfos(true,this);
            }
            else
            {
                var weapon = m_CurrentShop.CurrentItems[buyItemIndex] as WeaponItemData;
                var data = weaponDataStore.FindWithId(weapon.weaponID);

                infoBar.ViewCurrentWeaponInfos(true, this,data.slotType == WeaponSlotType.MainWeapon);
            }

            // プレイヤーが選択するまで待機
            yield return new WaitUntil(() => m_SelectReplaseItemIndex != -1);

            infoBar.CloseViewCurrentInfos(m_CurrentShop.m_ShopType);

            IsSelectingReplaceItem = false;

            //キャンセル値が帰ってきた場合、終了
            if (m_SelectReplaseItemIndex == -2)
            {
                AudioManager.Instance.PlayUISound("MenuCancel02");
                ChangeMenuState(state);
                yield break;
            }

            AudioManager.Instance.PlayUISound("MenuConfirm");

            m_CurrentShop.BuyItem(buyItemIndex,this);

            m_CurrentShop.UpdateShopItem(buyItemIndex, this);

            UpdatePriceColors();

            ChangeMenuState(state);

            yield return m_SelectReplaseItemIndex;
        }

        public void ItemButtonClicked(int index)
        {
            m_SelectReplaseItemIndex = index;
        }

        public int GetReplaseItemSlot()
        {
            return m_SelectReplaseItemIndex;
        }

        public void SetActiveCurrentInfo(bool IsActive)
        {
            var infoBar = GetComponentInParent<PlayerInfoBar>();
            infoBar.SetActiveCurrentInfo(IsActive);
        }
    }
}
