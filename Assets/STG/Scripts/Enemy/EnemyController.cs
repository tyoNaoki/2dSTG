using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using App.BaseSystem.DataStores.ScriptableObjects.Status;
using Unity.STG.Player;
using Unity.STG.Game;
using Unity.STG.Item;
using Unity.STG.UI;

namespace Unity.STG.Enemy
{
    public enum EnemyType
    {
        StraightEnemy,
        FollowPlayerEnemy,
        ChargeEnemy
    }

    public class EnemyController : MonoBehaviour
    {
        public float MaxLifeTime = 20.0f;

        private float m_CollisionDamage;
        private int m_Score;
        public int CoinExp { get; private set; }

        private string ID;
        Health m_EnemyHealth;
        MovementBase m_Movement;
        Animator m_Animator;
        Actor m_Actor;
        SpriteRenderer m_Renderer;

        EnemyType m_EnemyType;

        public float AnimRotation { get; set; }
        bool m_IsFlip;

        // Start is called before the first frame update
        void Awake()
        {
            m_EnemyHealth = GetComponent<Health>();
            m_EnemyHealth.OnDamaged += OnDamaged;
            m_EnemyHealth.OnHealed += OnHealed;
            m_EnemyHealth.OnDie += OnDie;

            m_Renderer = GetComponent<SpriteRenderer>();
            m_Animator = GetComponent<Animator>();
        }

        private void OnEnable()
        {
            if(!m_Actor) m_Actor = GetComponent<Actor>();
        }

        public bool OnInitialized(StatusData status,int level,Vector3 position,Quaternion rotation)
        {
            ID = status.Id;
            if (!m_EnemyHealth) return false;

            m_EnemyHealth.m_MaxHealth = (int)(status.MaxHp * Mathf.Pow(status.HpLevelUpValue, level-1));
            m_EnemyHealth.Initialze();

            m_Score = status.Score + (int)Mathf.Pow(status.ScoreLevelUpValue, level-1);

            CoinExp = status.CoinExp + status.CoinExpLevelUpValue * (level - 1);

            if (m_Movement) m_Movement.m_MoveSpeed = status.Speed;

            m_CollisionDamage = (int)(status.CollisionDamage * Mathf.Pow(status.CollisionDamageLevelUpValue, level));

            m_EnemyType = status.EnemyType;
            gameObject.transform.position = position;
            AnimRotation = rotation.eulerAngles.z;

            return true;
        }

        // Update is called once per frame
        void Update()
        {
            if (m_EnemyHealth.IsDead)
            {
                //ステージの下に向かって直線移動するだけ
                transform.position += GameDirector.Instance.CurrentStageScrollVelocity * Time.deltaTime;
                return;
            } 

            SetRotationInAnimation();

            if (m_Movement)
            {
                m_Movement.OnMovement();
            }
            else
            {
                //ステージの下に向かって直線移動するだけ
                transform.position += GameDirector.Instance.CurrentStageScrollVelocity * Time.deltaTime;

                if (transform.position.y < -GameDirector.Instance.m_MoveRange.y)
                {
                    Release();
                    return;
                }
            }
        }

        private void SetRotationInAnimation()
        {
            if (AnimRotation > -90 && AnimRotation < 90)
            {
                m_Renderer.flipX = false;
            }
            else
            {
                m_Renderer.flipX = true;
            }
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.gameObject.CompareTag("Player"))
            {
                Health health = collision.gameObject.GetComponent<Health>();
                health.TakeDamage(m_CollisionDamage);
                Release();
            }
        }

        void OnDamaged(float damageValue)
        {
            //ダメージ数値をステージ上で可視化
            PopUpTextSpawner.Instance.PopUpText(
                PopUpTextSpawner.TextType.EnemyDamage,
                (int)damageValue,
                transform.position
                );

            m_Animator.SetTrigger("Hit");

            AudioManager.Instance.PlaySound("Hit",transform.position,1.0f);
        }

        void OnHealed(float healValue) { }

        public void Release()
        {
            if (isActiveAndEnabled)
            {
                m_Actor.OnRelease(ID);
            }
        }

        void OnDie(GameObject gameObject)
        {
            PlayerController.m_Player.AddScore(m_Score);

            if (CheckIfTriggerExists(m_Animator, "Death"))
            {
                m_Animator.SetTrigger("Death");
                return;
            }
            
            Release();
        }

        public void SetMovement(MovementBase movement)
        {
            m_Movement = movement;
        }
        public bool CheckIfTriggerExists(Animator animator, string triggerName)
        {
            foreach (var param in animator.parameters)
            {
                if (param.name == triggerName && param.type == AnimatorControllerParameterType.Trigger)
                {
                    return true;
                }
            }
            return false;
        }


    }
}
