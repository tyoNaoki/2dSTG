using System.Collections.Generic;
using UnityEngine;
using Unity.STG.Player;

namespace App.BaseSystem.DataStores.ScriptableObjects.Status
{
    public enum WeaponSlotType
    {
        MainWeapon,
        SubWeapon
    }

    /// <summary>
    /// shopÇÃïêäÌÉAÉCÉeÉÄèÓïÒ
    /// </summary>
    [CreateAssetMenu(fileName = "Data_WeaponItem_", menuName = "ScriptableObject/Data/Shop/ItemData/Weapon")]
    public class WeaponItemData : ItemData
    {
        [SerializeField]
        private string Tag;
        public string tag => Tag;

        private ItemTag m_ItemTag;

        [SerializeField]
        private string WeaponID;
        public string weaponID => WeaponID;

        [SerializeField]
        private List<string> RemoveItemIDs;
        public List<string> removeItemIDs => RemoveItemIDs;

        private void OnEnable()
        {
            m_ItemTag = new ItemTag(Tag);
        }

        public override void GetItem()
        {
            var weapons = PlayerController.m_Player.GetComponent<WeaponManager>().GetAllWeapon();
            for (int i = 0; i < weapons.Length; i++)
            {
                if (weapons[i] == null) continue;

                if (weapons[i].WeaponID == WeaponID)
                {
                    foreach (var enhance in GetEnhancements())
                    {
                        weapons[i].AddEnhancement(enhance);
                    }
                    
                    break;
                }
            }
        }

        public void GetItem(int slot)
        {
            var status = FindObjectOfType<WeaponDataStore>().FindWithId(WeaponID);

            if (status == null || status.prefab == null) return;

            PlayerController.m_Player.GetComponent<WeaponManager>().AddWeapon(status.prefab,slot);
        }

        public override List<ItemData> Remove(List<ItemData> list)
        {
            var result = base.Remove(list);

            if (RemoveItemIDs.Count == 0) return result;

            foreach(string id in RemoveItemIDs)
            {
                ItemData removeItem = null;
                foreach (var item in list)
                {
                    if (item.Id == id)
                    {
                        removeItem = item;
                        break;
                    }
                }

                if (removeItem != null)
                {
                    list.Remove(removeItem);
                    result.Add(removeItem);
                }
            }

            return result;
        }

        public override ItemData Unlock()
        {
            return Unlock(null);
        }

        public ItemData Unlock(string tag)
        {
            if (!m_ItemTag.CanUnlock(tag)) return null;

            return this;
        }
    }
}
