using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.STG.Weapon;
using App.BaseSystem.DataStores.ScriptableObjects.Status;

namespace Unity.STG.Player
{
    [RequireComponent(typeof(PlayerInputHandler))]
    public class WeaponManager : MonoBehaviour
    {
        [Tooltip("List of weapon the player will start with")]

        //0:Left
        //1:Right
        WeaponController[] m_ActiveWeaponSlots;

        PlayerInputHandler m_InputHandler;
        PlayerController m_PlayerCharacterController;
        WeaponDataStore m_WeaponDataStore;
        BulletDataStore m_BulletDataStore;
        WeaponIndicator m_WeaponIndicator;

        private void Awake()
        {
            m_InputHandler = GetComponent<PlayerInputHandler>();
            m_PlayerCharacterController = GetComponent<PlayerController>();
            m_WeaponDataStore = FindObjectOfType<WeaponDataStore>();
            m_BulletDataStore = FindObjectOfType<BulletDataStore>();
            m_WeaponIndicator = GetComponentInChildren<WeaponIndicator>();
        }

        public void Initialzie(int length)
        {
            m_ActiveWeaponSlots = new WeaponController[length];
        }

        // Update is called once per frame
        void Update()
        {
            if (!m_InputHandler.CanProcessInput()) return;

            bool hasLeftFired = false;
            bool hasRightFired = false;

            //左武器
            if (m_ActiveWeaponSlots[0]!=null) {
                hasLeftFired = m_ActiveWeaponSlots[0].HandleShootInputs(
                m_InputHandler.GetInputLeft().inputDown,
                m_InputHandler.GetInputLeft().inputHeld,
                m_InputHandler.GetInputLeft().inputUp);
            }
            // 右武器
            if (m_ActiveWeaponSlots[1] != null)
            {
                hasRightFired = m_ActiveWeaponSlots[1].HandleShootInputs(
                m_InputHandler.GetInputRight().inputDown,
                m_InputHandler.GetInputRight().inputHeld,
                m_InputHandler.GetInputRight().inputUp);
            }

            //AutoWeapon
            for (int i = 2; i < m_ActiveWeaponSlots.Length; i++)
            {
                m_ActiveWeaponSlots[i]?.HandleShootInputs(false, false, false, true);
            }
        }

        public bool AddWeapon(WeaponController weaponPrefab,int index)
        {
            //範囲外かすでに装備されているか
            if (index >= m_ActiveWeaponSlots.Length||index<0||ContainsActiveWeapons(weaponPrefab)) return false;

            //すでに入っているインスタンスがあれば削除
            if (m_ActiveWeaponSlots[index] != null)
            {
                m_ActiveWeaponSlots[index].Finitialize();
                Destroy(m_ActiveWeaponSlots[index]);
            }

            var status = m_WeaponDataStore.FindWithId(weaponPrefab.WeaponID);
            if (status == null) return false;

            WeaponController weaponInstance = Instantiate<WeaponController>(weaponPrefab);
            weaponInstance.Owner = gameObject;
            weaponInstance.Initialize(status, m_BulletDataStore.FindWithId(weaponPrefab.BulletPrefab.ID));
            weaponInstance.SourcePrefab = weaponPrefab.gameObject;
            m_ActiveWeaponSlots[index] = weaponInstance;

            //UI設定
            m_WeaponIndicator.SetWeaponIndicator(index,weaponInstance);

            return true;
        }

        public bool RemoveWeapon(int index)
        {
            if (m_ActiveWeaponSlots[index] == null) return false;

            WeaponController weapon = m_ActiveWeaponSlots[index];

            m_ActiveWeaponSlots[index] = null;

            Destroy(weapon);
            return true;
        }

        public WeaponController[] GetAllWeapon()
        {
            return m_ActiveWeaponSlots;
        }

        public WeaponController GetWeaponInSlot(int index)
        {
            return m_ActiveWeaponSlots[index]; 
        }

        public int GetEmptyWeaponSlotIndex()
        {
            for (int i = 0; i < m_ActiveWeaponSlots.Length; i++)
            {
                if (m_ActiveWeaponSlots[i] == null) return i;
            }

            //空の武器スロットがない場合、代わりに-1を返す
            return -1;
        }

        public bool ContainsActiveWeapons(WeaponController prefab)
        {
            for (int i = 0; i < m_ActiveWeaponSlots.Length; i++)
            {
                if (m_ActiveWeaponSlots[i] == null) continue;

                if (m_ActiveWeaponSlots[i].SourcePrefab == prefab) return true;
            }

            return false;
        }
    }
}