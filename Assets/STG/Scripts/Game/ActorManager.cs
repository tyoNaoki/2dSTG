using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using Unity.STG.Enemy;

namespace Unity.STG.Game
{
    public class ActorManager : MonoBehaviour
    {
        private Dictionary<string,CustomObjectPool<Actor>> objectPools = new Dictionary<string, CustomObjectPool<Actor>>();
        public bool CreateObjectPool(string id,GameObject prefab,ActorFactory actorFactory,int count)
        {
            if (CreatedObjectPool(id)) return false;

            CustomObjectPool <Actor> pool = new CustomObjectPool<Actor>(
                () => OnCreatePooledObject(prefab, actorFactory),
                OnGetFromPool,
                OnReleaseToPool,
                OnDestroyPooledObject
            );

            pool.Create(count);
            objectPools[id] = pool;

            return true;
        }

        public void RemoveObjectPool(string id)
        {
            if (!CreatedObjectPool(id)) return;

            objectPools[id].ClearPool();
        }

        Actor OnCreatePooledObject(GameObject prefab,ActorFactory factory)
        {
            Actor actor = factory.Create(prefab);
            actor.Initialize(prefab,this);
            return actor;
        }

        void OnGetFromPool(Actor actor)
        {
            actor.gameObject.SetActive(true);
        }

        void OnReleaseToPool(Actor actor)
        {
            actor.gameObject.SetActive(false);
        }

        void OnDestroyPooledObject(Actor actor)
        {
            Destroy(actor);
        }

        public Actor Get(string id)
        {
            if (CreatedObjectPool(id))
            {
                return objectPools[id].Get();
            }
            else
            {
                Debug.LogError("No pool exists for "+ id +" prefab.");
                return null;
            }
        }

        public void Release(string id,Actor actor)
        {
            objectPools[id].Release(actor);
        }

        public bool CreatedObjectPool(string id)
        {
            return objectPools != null&&objectPools.ContainsKey(id);
        }

        public int GetCreatedCount(string id)
        {
            if (objectPools == null || !objectPools.ContainsKey(id)) return 0;

            return objectPools[id].Count();
        }

        public int GetActiveCount(string id)
        {
            if (objectPools == null || !objectPools.ContainsKey(id)) return 0;

            return objectPools[id].ActiveCount();
        }
    }
}
