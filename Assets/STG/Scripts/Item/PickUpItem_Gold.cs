using UnityEngine;
using Unity.STG.Player;

namespace Unity.STG.Item
{
    public class PickUpItem_Gold : PickUpItemBase
    {
        
        [SerializeField]int gold; // Šl“¾‚·‚é‹àŠz

        public override void OnPickUp(GameObject player)
        {
            player.GetComponent<PlayerController>().AddGold(gold);

        }
    }
}
