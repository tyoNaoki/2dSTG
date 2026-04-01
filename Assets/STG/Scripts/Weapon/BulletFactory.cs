using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.STG.Weapon;
using Unity.STG.Game;

//’e‚ÌŠî’êFactoryƒNƒ‰ƒX

namespace Unity.STG.Weapon
{
    public class BulletFactory : ActorFactory
    {
        public override GameObject CreateObject(GameObject prefab) {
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
