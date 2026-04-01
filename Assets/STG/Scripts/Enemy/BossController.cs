using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using App.BaseSystem.DataStores.ScriptableObjects.Status;
using Unity.STG.Player;
using Unity.STG.Game;
using Unity.STG.Weapon;

namespace Unity.STG.Enemy
{
    public class BossController : MonoBehaviour
    {
        public enum BossSoundType
        {
            SpawnBoss,
            Damage,
            Die
        }

        [System.Serializable]
        public struct BossSoundInfo
        {
            public BossSoundType soundType;
            public string SoundID;
        }

        public string ID;
        public List<BossSoundInfo> SoundIDs;

        private int m_Score;
        private float m_CollisionDamage;
        
        Health m_EnemyHealth;
        SpriteRenderer m_Renderer;
        public Animator m_Animator { get; private set; }
        public float AnimRotation { get; set; }
        public List<BossMovementBase> Movements;
        public List<GameObject> EnableObjects;

        private float m_DelayTime = 0.0f;
        private BossMovementBase m_CurrentMovement;
        
        private void Awake()
        {
            m_EnemyHealth = GetComponent<Health>();
            m_EnemyHealth.OnDamaged += OnDamaged;

            m_EnemyHealth.OnDie += OnDie;
            m_Renderer = GetComponent<SpriteRenderer>();
            m_Animator = GetComponent<Animator>();
        }

        public bool OnInitialized(StatusData status)
        {
            if (!m_EnemyHealth||Movements.Count == 0) return false;

            m_EnemyHealth.m_MaxHealth = (int)(status.MaxHp);
            m_EnemyHealth.Initialze();

            m_Score = status.Score;

            m_CollisionDamage = status.CollisionDamage;
            
            AnimRotation = transform.rotation.eulerAngles.z;

            foreach (var movement in Movements)
            {
                movement.OnFinish += FinishMovement;
            }

            // 初期状態を設定
            m_CurrentMovement = Movements[0];
            m_CurrentMovement.OnStart();

            OnPlaySound(BossSoundType.SpawnBoss);

            //スポーン時、行動開始前に遅延を入れる
            m_DelayTime = 0.5f;

            return true;
        }

        // Update is called once per frame
        void Update()
        {
            if (m_EnemyHealth.IsDead) return;

            if (m_DelayTime > 0.0f)
            {
                m_DelayTime -= Time.deltaTime;
                return;
            }

            m_CurrentMovement.OnUpdate();

            SetRotationInAnimation();
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.gameObject.CompareTag("Player"))
            {
                Health health = collision.gameObject.GetComponent<Health>();
                health.TakeDamage(m_CollisionDamage);
            }
        }

        private void SetRotationInAnimation()
        {
            Vector3 direction = (PlayerController.m_Player.transform.position - gameObject.transform.position).normalized;

            AnimRotation = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            if (AnimRotation > -90 && AnimRotation < 90)
            {
                m_Renderer.flipX = false;
            }
            else
            {
                m_Renderer.flipX = true;
            }
        }

        void Flush(float value)
        {
            m_Renderer.color = new Color(value, value, value, 1);
        }

        void EndFlush()
        {
            m_Renderer.color = new Color(0.5f, 0.5f, 0.5f, 1);
        }

        void OnDamaged(float damageValue)
        {
            
            Flush(1.0f);
            OnPlaySound(BossSoundType.Damage);
            Invoke("EndFlush", 0.1f);
        }

        void OnDie(GameObject gameObject)
        {
            foreach (var enableObejct in EnableObjects)
            {
                enableObejct.SetActive(false);
            }

            OnPlaySound(BossSoundType.Die);
            m_Animator.SetTrigger("Dead");
            
            PlayerController.m_Player.AddScore(m_Score);
        }

        void Shot()
        {
            m_CurrentMovement.UseWeapon.TryShoot();
        }

        void FinishMovement()
        {
            // ランダムに新しい状態を選択
            if (Movements.Count <= 1) return;

            int randomIndex;

            do
            {
                randomIndex = Random.Range(0, Movements.Count);
            } while (Movements[randomIndex] == m_CurrentMovement); // 現在の状態以外を選択

            m_CurrentMovement = Movements[randomIndex];

            m_CurrentMovement.OnStart();
        }

        void Dead()
        {
            Destroy(this.gameObject);
        }

        string GetSoundID(BossSoundType bossSoundType)
        {
            foreach (BossSoundInfo soundInfo in SoundIDs)
            {
                if (soundInfo.soundType == bossSoundType)
                {
                    return soundInfo.SoundID;
                }
            }

            return null;
        }

        void OnPlaySound(BossSoundType bossSoundType)
        {
            AudioManager.Instance.PlaySound(GetSoundID(bossSoundType), transform.position, 1.0f);
        }
    }
}
