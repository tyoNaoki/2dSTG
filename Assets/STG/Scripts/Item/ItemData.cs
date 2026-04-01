using UnityEngine;
using System.Collections.Generic;
using Unity.STG.Weapon;
using Unity.STG.Item;

namespace App.BaseSystem.DataStores.ScriptableObjects.Status
{
    /// <summary>
    /// shop‚ÌƒAƒCƒeƒ€î•ñ
    /// </summary>
    [CreateAssetMenu(fileName = "Data_Item_",menuName = "ScriptableObject/Data/Shop/ItemData")]
    public class ItemData : BaseData
    {
        [Header("Šî‘bî•ñ")]
        [SerializeField]
        private Sprite ItemIcon;
        public Sprite itemIcon => ItemIcon;

        [SerializeField]
        private Color ItemColor;
        public Color itemColor => ItemColor;

        [SerializeField]
        private ITEMType ItemType;
        public ITEMType itemType => ItemType;

        [SerializeField]
        private string ItemDescription;
        public string itemDescription => ItemDescription;

        [SerializeField]
        private int Price;
        public int price => Price;

        [SerializeField]
        private int ItemLevel;
        public int itemLevel => ItemLevel;

        [SerializeField]
        private List<EnhanceBase> Enhancement;
        public List<EnhanceBase> enhancement => Enhancement;

        [SerializeField]
        private ShopType shopType;
        public ShopType type => shopType;

        public List<EnhanceBase> GetEnhancements()
        {
            return Enhancement;
        }

        public virtual void GetItem() {; }

        public virtual ItemData Unlock() 
        {
            return this;
        }

        public virtual List<ItemData> Remove(List<ItemData> list)
        {
            list.Remove(this);
            return new List<ItemData> { this};
        }
    }
}
