using System.Collections.Generic;
using UnityEngine;
using Unity.STG.Item;

namespace App.BaseSystem.DataStores.ScriptableObjects.Status
{
    [CreateAssetMenu(menuName = "ScriptableObject/DataBase/Shop")]
    public class ShopDataBase : BaseDataBase<ItemDataList>
    {
        public List<ItemData> FindItemListWithShopType(ShopType shopType)
        {
            foreach (var list in ItemList)
            {
                if (list.shopType == shopType)
                {
                    return list.ItemDatas;
                }
            }

            return null;
        }
    }
}
