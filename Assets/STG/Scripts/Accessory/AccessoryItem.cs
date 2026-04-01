using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.STG.Item;
using Unity.STG.Weapon;
using App.BaseSystem.DataStores.ScriptableObjects.Status;

namespace Unity.STG.Accessory
{
    public class AccessoryItem : MonoBehaviour
    {
        public AccessoryItemData itemData { get; private set; }

        private List<AccessoryEnhanceBase> m_ActiveEnhances;

        public void Initialize(AccessoryItemData data)
        {
            m_ActiveEnhances = new List<AccessoryEnhanceBase>();

            itemData = data;
            var enhancePrefabs = data.GetEnhancements();

            foreach (var enhance in enhancePrefabs)
            {
                AccessoryEnhanceBase enhanceInstance = Instantiate<EnhanceBase>(enhance) as AccessoryEnhanceBase;
                enhanceInstance.Initialize();
                m_ActiveEnhances.Add(enhanceInstance);
            }
        }

        public void Apply()
        {
            foreach (var enhance in m_ActiveEnhances)
            {
                enhance.ApplyEffect();
            }
        }

        private void RemoveEnhancement()
        {
            foreach (var enhance in m_ActiveEnhances)
            {
                enhance.RemoveEffect();
            }
        }

        public void Finitialize()
        {
            RemoveEnhancement();

            ItemManager manager = FindObjectOfType<ItemManager>();

            manager?.AddShopItem(itemData.Id, ShopType.Accessory);
        }
    }
}
