using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.STG.Game;
using Unity.STG.Player;

namespace Unity.STG.Item
{
    public enum DropItemCategory
    { 
        Coin,
        BigCoin,
        HealPotion
    }

    public class DropItem : MonoBehaviour
    {
        public string Id;
        public float m_MoveSpeed;
        public DropItemCategory category;

        private PickUpItemBase m_PickUpItem;
        private Actor m_Actor;

        private void Start()
        {
            m_PickUpItem = GetComponent<PickUpItemBase>();
            m_Actor = GetComponent<Actor>();
        }

        // Update is called once per frame
        private void Update()
        {
            if (m_PickUpItem && PlayerController.m_Player) {
                
                Vector3 direction = (PlayerController.m_Player.transform.position - transform.position).normalized;
                transform.position += direction * m_MoveSpeed * Time.deltaTime;
            }
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.gameObject.CompareTag("Player"))
            {
                m_PickUpItem.OnPickUp(collision.gameObject);
                m_Actor.OnRelease(Id);
            }
        }
    }
}
