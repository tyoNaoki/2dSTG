using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Unity.STG.Player {

    public class PlayerFactory
    {
        public PlayerController CreatePlayer(PlayerController prefab,Vector3 position,Quaternion rotaion) {
            
            PlayerController player = GameObject.Instantiate(prefab,position,rotaion).GetComponent<PlayerController>();
            return player;
        }
    }
}
