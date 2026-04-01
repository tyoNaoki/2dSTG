using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.STG.Game;
using System.Linq;
using App.BaseSystem.DataStores.ScriptableObjects.Status;

namespace Unity.STG.Weapon
{
    public class BulletManager : MonoBehaviour
    {
        //作成する弾と数
        public Data_BulletCreateList BulletCreateListData;

        private Dictionary<string, BulletInfo> m_BulletDict = new Dictionary<string, BulletInfo>();

        private ActorManager m_ActorManager;

        private BulletDataStore m_BulletDataStore;

        public void Awake()
        {
            m_ActorManager = gameObject.GetComponent<ActorManager>();
            m_BulletDataStore = FindObjectOfType<BulletDataStore>();

            m_BulletDict.Clear();
            foreach (BulletInfo bulletInfo in BulletCreateListData.CreateBulletList)
            {
                if (!string.IsNullOrEmpty(bulletInfo.prefab.ID))
                {
                    m_BulletDict[bulletInfo.prefab.ID] = bulletInfo;
                }
            }
        }

        public void CreateWeaponBullet(string id)
        {
            //作成リストに含まれていない
            if (!m_BulletDict.ContainsKey(id)) return;

            BulletInfo createBullet = m_BulletDict[id];

            int createCount = createBullet.CreateCount;
            BulletFactory factory = new BulletFactory();

            bool result = m_ActorManager.CreateObjectPool(id,createBullet.prefab.gameObject,factory,createCount);

            if (!result) Debug.LogError(createBullet.prefab.gameObject + " Create Falled");
        }

        public void RemoveWeaponBullet(string id)
        {
            if (!m_BulletDict.ContainsKey(id)) return;

            BulletInfo removeBullet = m_BulletDict[id];

            m_ActorManager.RemoveObjectPool(id);
        }

        public int GetActiveBulletCount(string id)
        {
            if (!m_BulletDict.ContainsKey(id)) return 0;

            return m_ActorManager.GetActiveCount(id);
        }

        public BulletStatus FindBulletStatusWithID(string id)
        {
            return m_BulletDataStore.FindWithId(id);
        }

        public BulletBase SpawnBullet(string id, Vector3 spawnPosition, Quaternion rotation)
        {
            Actor bullet = m_ActorManager.Get(id);
            bullet.transform.position = spawnPosition;
            bullet.transform.rotation = rotation;

            return bullet.GetComponent<BulletBase>();
        }

        //シーン内の全ての弾を非アクティブにする
        public void ReleaseActiveBullets()
        {
            BulletBase[] activeBullets = FindObjectsOfType<BulletBase>();
            foreach (BulletBase bullet in activeBullets)
            {
                bullet.Release();
            }
        }
    }
}
