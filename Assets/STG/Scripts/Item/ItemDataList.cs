using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.STG.Item;

namespace App.BaseSystem.DataStores.ScriptableObjects.Status
{
    [CreateAssetMenu(fileName = "Data_ItemList_", menuName = "ScriptableObject/Data/Shop/ItemDataList")]
    public class ItemDataList : BaseData
    {
        public List<ItemData> ItemDatas;

        public ShopType shopType;
    }
}
