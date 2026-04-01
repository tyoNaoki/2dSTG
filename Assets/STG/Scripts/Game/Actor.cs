using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Unity.STG.Game
{

    public class Actor : MonoBehaviour
    {
        private ActorManager m_ActorManager;
        public GameObject m_SourcePrefab { get; private set; }

        public void Initialize(GameObject prefab,ActorManager actorManager) 
        {
            m_SourcePrefab = prefab;
            m_ActorManager = actorManager;
        }

        public void OnRelease(string id)
        {
            m_ActorManager?.Release(id,this);
        }
    }
}

