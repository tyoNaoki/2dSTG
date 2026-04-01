using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.STG.Weapon;

namespace Unity.STG.Weapon
{
    [System.Serializable]
    public struct BulletInfo
    {
        public BulletBase prefab;
        public int CreateCount;
    }

    /// <summary>
    /// ’e‚Ì–‘Oì¬ƒŠƒXƒg
    /// </summary>
    [CreateAssetMenu(menuName = "ScriptableObject/Data/CreateBulletData")]
    public class Data_BulletCreateList : ScriptableObject
    {
        public List<BulletInfo> CreateBulletList = new List<BulletInfo>();
    }
}
