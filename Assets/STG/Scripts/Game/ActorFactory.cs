using UnityEngine;

namespace Unity.STG.Game
{
    public abstract class ActorFactory
    {
        public Actor Create(GameObject prefab)
        {
            GameObject obj= CreateObject(prefab);
            Actor actor = obj.GetComponent<Actor>();
            if (actor == null)
            {
                Debug.LogError(prefab.name + " Create GetComponent<Actor>() is null");
                actor = obj.AddComponent<Actor>();
            }
            return actor;
        }
        public abstract GameObject CreateObject(GameObject prefab);
    }
}
