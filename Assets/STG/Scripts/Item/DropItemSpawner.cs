using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.STG.Game;
using Unity.STG.Utiles;

namespace Unity.STG.Item
{
    [System.Serializable]
    public struct DropItemInfo
    {
        public DropItem prefab;
        public int CreateNum;
        public MinMaxVector3 spawnRange;
    }

    public class DropItemSpawner : MonoBehaviour
    {
        public List<DropItemInfo> dropInfos;
        public Vector3 SpawnRotation;

        ActorManager m_ActorManager;

        private void Start()
        {
            m_ActorManager = GetComponent<ActorManager>();

            foreach (var info in dropInfos)
            {
                m_ActorManager.CreateObjectPool(info.prefab.Id,info.prefab.gameObject,new DropItemFactory(),info.CreateNum);
            }
        }

        public void SpawnDropItem(int spawnCount,DropItemCategory category,Vector3 location)
        {
            for (int s = 0; s < spawnCount; s++)
            {
                var info = GetSpawnDropInfo(category);

                var dropItem = m_ActorManager.Get(info.prefab.Id);

                if (dropItem == null)
                {
                    Debug.LogError("dropItem " + info.prefab.Id + " spawn faild");
                    return;
                }

                dropItem.transform.position = info.spawnRange.GetValueFromRatio(Random.Range(0.0f, 1.0f)) + location;
                dropItem.transform.rotation = Quaternion.Euler(SpawnRotation);
            }
        }

        DropItemInfo GetSpawnDropInfo(DropItemCategory dropCategory)
        {
            foreach (var info in dropInfos)
            {
                if (info.prefab.category == dropCategory)
                {
                    return info;
                }
            }

            return default;
        }

    }
}
