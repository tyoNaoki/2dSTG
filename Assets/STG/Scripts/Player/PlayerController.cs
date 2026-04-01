using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Unity.STG.Game;
using Unity.STG.Weapon;
using Unity.STG.UI;
using Unity.STG.Accessory;
using App.BaseSystem.DataStores.ScriptableObjects.Status;

namespace Unity.STG.Player {
    public class PlayerController : MonoBehaviour
    {
        public enum PlayerSoundType
        {
            PickUpCoin,
            PayCoin,
            Heal,
            Damage,
            Die
        }

        [System.Serializable]
        public struct PlayerSoundInfo
        {
            public PlayerSoundType soundType;
            public string SoundID;
        }

        public Sprite MouseCursor;
        public List<PlayerSoundInfo> SoundIDs;

        public float m_MoveSpeed { get; set; }
        public Vector3 CharacterVelocity { get; set; }
        static public Vector3 MousePosition;

        PlayerInputHandler m_InputHandler = null;

        Health m_PlayerHealth = null;
        public int CurrentGold { get; set; } // 現在の経験値
        public int CurrentScore { get; set; } //現在のスコア
        public Data_PlayerStatus PlayerStatus;

        public static PlayerController m_Player = null;

        //三つまで持てる状態
        private List<AccessoryItem> m_AccessoryItems = null;

        private WeaponManager m_WeaponManager = null;
        private SpriteRenderer m_Sprite = null;
        private Animator m_Animator = null;

        public Func<int, int> GoldModificationFunc;

        private void Awake()
        {
            m_Player = this;
            m_InputHandler = PlayerInputHandler.s_InputHandler;

            m_PlayerHealth = GetComponent<Health>();
            m_PlayerHealth.OnDie += OnDie;
            m_PlayerHealth.OnDamaged += OnDamaged;
            m_PlayerHealth.OnHealed += OnHealed;

            m_WeaponManager = GetComponent<WeaponManager>();
            m_Sprite = GetComponent<SpriteRenderer>();
            m_Animator = GetComponent<Animator>();
            CursorMode cursorMode = CursorMode.Auto;
            Vector2 hotSpot = Vector2.zero;
            Cursor.SetCursor(MouseCursor.texture, hotSpot, cursorMode);
        }

        void Flush(float value)
        {
            m_Sprite.color = new Color(value, value, value, 1);
        }

        void EndFlush()
        {
            m_Sprite.color = new Color(0.5f, 0.5f, 0.5f, 1);
        }

        public void Start()
        {
            m_PlayerHealth.m_MaxHealth = PlayerStatus.MaxHp;
            m_PlayerHealth.Initialze();

            m_MoveSpeed = PlayerStatus.Speed;

            var weaponManager = GetComponent<WeaponManager>();

            m_AccessoryItems = m_AccessoryItems = new List<AccessoryItem>(new AccessoryItem[PlayerStatus.MaxAccessorySlot]);
            weaponManager.Initialzie(PlayerStatus.MaxWeaponSlot);

            //初期アクセサリー設定
            for (int i = 0; i < PlayerStatus.MaxAccessorySlot; i++)
            {
                if (i >= PlayerStatus.StartingAccessories.Count) break;

                if (PlayerStatus.StartingAccessories[i] == null) continue;

                GameObject accessoryPrefab = Resources.Load<GameObject>("AccessoryItemPrefab");

                var accessoryItem = Instantiate(accessoryPrefab);

                var accessoryComp = accessoryItem.GetComponent<AccessoryItem>();

                var info = PlayerStatus.StartingAccessories[i];

                accessoryComp.Initialize(
                    info
                    );

                AddAccessory(accessoryComp, i);
            }

            //初期武器設定
            for (int i = 0; i < PlayerStatus.MaxWeaponSlot; i++) {
                if (i >= PlayerStatus.StartingWeapons.Count) break;

                if (PlayerStatus.StartingWeapons[i] == null) continue;

                weaponManager.AddWeapon(PlayerStatus.StartingWeapons[i], i);
            }

            m_Animator.SetBool("Dead", false);

        }


        // Update is called once per frame
        void Update()
        {
            CalcMousePosition();
            if (!m_PlayerHealth.IsDead) {
                PlayerInputMovement();
            }
        }

        void PlayerInputMovement()
        {
            if (!m_InputHandler.CanProcessInput()) return;

            {
                //入力取得
                Vector3 inputDirection = m_InputHandler.GetAxisInput();

                //通常
                {
                    CharacterVelocity = inputDirection * m_MoveSpeed * Time.deltaTime;
                    if (inputDirection.magnitude > 0.1f) {
                        SetCharacterSpriteRotation(inputDirection);
                    }
                }

                //スクリーンの境界に基づいて新しい位置を計算
                Vector3 position = transform.position + CharacterVelocity;
                Vector3 screenPosition = Camera.main.WorldToViewportPoint(position);

                Vector2 playerMoveRange = GameDirector.Instance.m_MoveRange;

                // キャラクターのサイズを考慮して移動範囲を制限
                position.x = Mathf.Clamp(position.x, -playerMoveRange.x, playerMoveRange.x);
                position.y = Mathf.Clamp(position.y, -playerMoveRange.y, playerMoveRange.y);

                // キャラクターを移動
                transform.position = position;
            }
        }

        public bool PlayerMovement(Vector3 nextPosition,float arrivedRange,float speedMod)
        {
            // 到達判定
            if (Vector3.Distance(nextPosition, transform.position) <= arrivedRange)
            {
                transform.position = nextPosition;
                return true;
            }

            // 方向と移動速度を計算
            Vector3 direction = (nextPosition - transform.position).normalized; // 正規化された方向
            float distanceToMove = m_MoveSpeed * Time.deltaTime * speedMod;

            if (direction.magnitude > 0.1f)
            {
                // キャラクターの回転を設定
                SetCharacterSpriteRotation(direction);
            }

            // 到達範囲に近い場合は位置を直接設定
            if (Vector3.Distance(nextPosition, transform.position + direction * distanceToMove) <= arrivedRange)
            {
                transform.position = nextPosition;
                return true;
            }

            // キャラクターを滑らかに移動
            transform.position = Vector3.MoveTowards(transform.position, nextPosition, distanceToMove);
            return false;
        }


        public void PlayerIdleMovement(bool isActive)
        {
            m_Animator.SetBool("Idle",isActive);
        }

        public void AddAccessory(AccessoryItem accessory,int index)
        {
            if (m_AccessoryItems.Count <= index) return;

            if (m_AccessoryItems[index] != null && m_AccessoryItems[index].itemData.Id == accessory.itemData.Id)
            {
                return;
            }

            //すでに入っているインスタンスがあれば削除
            if (m_AccessoryItems[index] != null)
            {
                m_AccessoryItems[index].Finitialize();
                Destroy(m_AccessoryItems[index]);
            }

            m_AccessoryItems[index] = accessory;
            accessory.Apply();
        }

        public List<AccessoryItem> GetAllAccessory()
        {
            return m_AccessoryItems;
        }

        public void AddGold(int gold)
        {
            if (GoldModificationFunc != null)
            {
                gold = GoldModificationFunc(gold);
            }

            //獲得量をステージ上で可視化
            PopUpTextSpawner.Instance.PopUpText(
                PopUpTextSpawner.TextType.Gold,
                gold,
                transform.position
                );

            CurrentGold += gold;
            OnPlaySound(PlayerSoundType.PickUpCoin);
        }

        public void PayGold(int gold)
        {
            if (CurrentGold < gold) return;

            CurrentGold -= gold;
            OnPlaySound(PlayerSoundType.PayCoin);
        }

        public void AddScore(int score)
        {
            CurrentScore += score;
        }

        void CalcMousePosition()
        {
            // カーソル位置を取得
            MousePosition = Input.mousePosition;
            MousePosition.z = gameObject.transform.position.z;
        }

        void SetCharacterSpriteRotation(Vector3 inputDirection)
        {
            if (Mathf.Abs(inputDirection.y) >= 0.0f)
            {
                if (Mathf.Abs(inputDirection.x) < 0.1f) return;
            }

            float angleDeg = Mathf.Atan2(inputDirection.y, inputDirection.x) * Mathf.Rad2Deg;

            if (angleDeg > -90 && angleDeg < 90)
            {
                m_Sprite.flipX = false;
            }
            else
            {
                m_Sprite.flipX = true;
            }
        }

        public bool IsDead()
        {
            return m_PlayerHealth.IsDead;
        }

        void OnDamaged(float damageValue)
        {
            //ダメージ数値をステージ上で可視化
            PopUpTextSpawner.Instance.PopUpText(
                PopUpTextSpawner.TextType.PlayerDamage,
                (int)damageValue,
                transform.position
                );

            Flush(1.0f);

            Invoke("EndFlush",0.1f);
            OnPlayRandomSound(PlayerSoundType.Damage);
        }

        void OnHealed(float healValue)
        {
            //回復量をステージ上で可視化
            PopUpTextSpawner.Instance.PopUpText(
                PopUpTextSpawner.TextType.Heal,
                (int)healValue,
                transform.position
                );

            OnPlaySound(PlayerSoundType.Heal);
        }

        void OnDie(GameObject gameObject)
        {
            OnPlaySound(PlayerSoundType.Die);
            m_Animator.SetBool("Dead",true);
            m_InputHandler.m_CanInput = false;
            GameDirector.Instance.GameOver();
        }

        void Dead()
        {
            m_Sprite.enabled = false;
        }

        void OnPlaySound(PlayerSoundType playerSoundType)
        {
            AudioManager.Instance.PlaySound(GetSoundID(playerSoundType),transform.position,1.0f);
        }

        void OnPlayRandomSound(PlayerSoundType playerSoundType)
        {
            AudioManager.Instance.PlaySound(GetRandomSoundID(playerSoundType), transform.position, 1.0f);
        }

        string GetSoundID(PlayerSoundType playerSoundType)
        {
            foreach (PlayerSoundInfo soundInfo in SoundIDs)
            {
                if (soundInfo.soundType == playerSoundType)
                {
                    return soundInfo.SoundID;
                }
            }

            return null;
        }

        string GetRandomSoundID(PlayerSoundType playerSoundType)
        {
            var sounds = new List<string>();
            foreach (PlayerSoundInfo soundInfo in SoundIDs)
            {
                if (soundInfo.soundType == playerSoundType)
                {
                    sounds.Add(soundInfo.SoundID);
                }
            }

            if (sounds.Count == 0) return null;

            int index = UnityEngine.Random.Range(0, sounds.Count);

            return sounds[index];
        }
    }
}

