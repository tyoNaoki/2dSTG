using UnityEngine;

namespace Unity.STG.Item
{
    public abstract class PickUpItemBase : MonoBehaviour
    {
        public abstract void OnPickUp(GameObject player);

    }
}
