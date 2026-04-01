using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.STG.Game;

namespace Unity.STG.Audio
{
    public class AudioFactory : ActorFactory
    {
        public override GameObject CreateObject(GameObject prefab)
        {
            GameObject instance = GameObject.Instantiate(prefab);

            if (instance == null)
            {
                Debug.LogError("Actor component is missing from the prefab.");
                return null;
            }

            return instance;
        }
    }
}
