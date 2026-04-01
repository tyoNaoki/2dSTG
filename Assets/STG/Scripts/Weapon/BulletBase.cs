using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using Unity.STG.Weapon;
using Unity.STG.Game;
using App.BaseSystem.DataStores.ScriptableObjects.Status;

namespace Unity.STG.Weapon
{
    

    public abstract class BulletBase : MonoBehaviour
    {
        public enum BulletMoveType
        {
            Normal,
            Reflection,
            Homing,
            Grenade,
            SelfTracking,
            Melee
        }

        public enum BulletSoundType
        {
            Explosion,
            Generate,
            Attack
        }

        [System.Serializable]
        public struct BulletSoundInfo
        {
            public BulletSoundType soundType;
            public string soundID;
        }

        public string ID;
        public List<BulletSoundInfo> SoundIDs;
        public GameObject Owner { get; private set; }
        public Vector3 InitialPosition { get; private set; }
        public Vector3 InitialDirection { get; private set; }
        public float InitialCharge { get; private set; }
        public bool IsBulletActive { get; set; }

        public UnityAction<WeaponController,BulletStatus> OnInitialize;

        public BulletMoveType m_MoveType { get; set; }

        public Vector3 m_Velocity;

        public float m_BulletDamage { get; set; }
        public float m_ChargeDamage { get; set; }
        public float m_BulletSpeed { get; set; }
        public Vector3 m_BulletScale { get; set; }
        public float m_AnimRotation { get; set; }

        public float m_CorrectRotation;

        private Actor m_Actor;
        private IBulletMovement m_BulletMovement;
        public Animator m_Animator { get; private set; }

        protected virtual void Awake()
        {
            m_Animator = GetComponent<Animator>();
            m_Actor = GetComponent<Actor>();
            m_BulletMovement = GetComponent<IBulletMovement>();
        }

        public void Initialize(WeaponController controller,BulletStatus status)
        {
            Owner = controller.Owner;
            InitialPosition = transform.position;
            InitialDirection = transform.up;
            InitialCharge = controller.CurrentCharge;
            m_MoveType = controller.CurrentBulletMoveType;

            m_BulletDamage = status.BulletDamage;
            m_BulletSpeed = status.BulletSpeed;
            m_BulletScale = status.BulletScale;

            if (m_Animator)
            {
                m_Animator.speed = 1.0f;
            }

            transform.localScale = m_BulletScale;

            OnInitialize?.Invoke(controller,status);

            status.OnInitialize?.Invoke(this, m_BulletMovement);
            
            if (m_MoveType == BulletMoveType.Normal||
                m_MoveType == BulletMoveType.Reflection||
                m_MoveType == BulletMoveType.Melee)
            {
                m_AnimRotation = transform.rotation.eulerAngles.z;
                transform.rotation = Quaternion.Euler(new Vector3(0, 0, m_AnimRotation + m_CorrectRotation));
            }
        }

        //衝突時のタグ判定用
        protected string GetTagOnTarget()
        {
            if (Owner&&!string.IsNullOrEmpty(Owner.tag))
            {
                if (Owner.CompareTag("Player"))
                {
                    return "Enemy";
                }

                if (Owner.CompareTag("Enemy"))
                {
                    return "Player";
                }
            }

            return "Untagged";
        }

        public void Release()
        {
            m_Actor.OnRelease(ID);

            if (IsInvoking("Release"))
            {
                // すでにセットされている場合はキャンセル
                CancelInvoke("Release");
            }
        }

        protected bool CanTakeDamage(GameObject gameObject)
        {
            if (string.IsNullOrEmpty(gameObject.tag)) return false;

            if (gameObject.CompareTag(GetTagOnTarget()))
            {
                Health health = gameObject.GetComponent<Health>();

                if (health&&!health.IsInvincible)
                {
                    health.TakeDamage(m_BulletDamage);
                    return true;
                }
            }

            return false;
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

        public bool CheckIfBoolExists(Animator animator, string boolName)
        {
            foreach (var param in animator.parameters)
            {
                if (param.name == boolName && param.type == AnimatorControllerParameterType.Bool)
                {
                    return true;
                }
            }
            return false;
        }

        public void SetTriggerOrRelease(Animator animator,string triggerName)
        {
            if (CheckIfTriggerExists(animator, triggerName))
            {
                animator.SetTrigger(triggerName);
            }
            else
            {
                Release();
            }
        }

        public string FindSoundID(BulletSoundType bulletSoundType)
        {
            foreach (BulletSoundInfo soundInfo in SoundIDs)
            {
                if (soundInfo.soundType == bulletSoundType)
                {
                    return soundInfo.soundID;
                }
            }

            return null;
        }

        public void OnPlaySound(BulletSoundType bulletSoundType)
        {
            var id = FindSoundID(bulletSoundType);
            if (!string.IsNullOrEmpty(id))
            {
                AudioManager.Instance.PlaySound(id, transform.position, 1.0f);
            }
        }
    }
}
