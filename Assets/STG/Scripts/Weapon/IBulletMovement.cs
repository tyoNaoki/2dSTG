using UnityEngine;

namespace Unity.STG.Weapon
{
    public interface IBulletMovement
    {
        void Movement(Transform transform, ref Vector3 velocity);
    }
}
