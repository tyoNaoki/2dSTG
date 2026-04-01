using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Unity.STG.Game
{
    public class Health : MonoBehaviour
    {
        [Tooltip("Maximum amount of health")] 
        public float m_MaxHealth = 10f;

        public UnityAction<float> OnDamaged;
        public UnityAction<float> OnHealed;
        public UnityAction<GameObject> OnDie;

        private Func<float,float> DamageModificationFunc;
        private float m_DamageModificationTimer;

        public float m_CurrentMaxHealth { get; private set; }
        public float m_CurrentHealth { get;private set; }
        public bool IsInvincible { get; set; }
        public bool CanHeal() => m_CurrentHealth < m_CurrentMaxHealth;
        public float GetRatio() => m_CurrentHealth / m_CurrentMaxHealth;
        public bool IsDead { get; private set; }

        private UnityAction DamageEvent;

        public void Initialze()
        {
            m_CurrentMaxHealth = m_MaxHealth;
            m_CurrentHealth = m_MaxHealth;
            IsDead = false;
            IsInvincible = false;
        }

        private void Update()
        {
            if (DamageModificationFunc != null)
            {
                m_DamageModificationTimer -= Time.deltaTime;
                if (m_DamageModificationTimer <= 0)
                {
                    DamageModificationFunc = null;
                }
            }
        }

        public void TakeHeal(float healValue)
        {
            float preHealth = m_CurrentHealth;

            //最大HPよりも高くなった場合、最大HPを代入する
            m_CurrentHealth = Mathf.Min(m_CurrentHealth + healValue, m_CurrentMaxHealth);

            float TakeHealValue = m_CurrentHealth - preHealth;

            OnHealed?.Invoke(TakeHealValue);
        }

        public void TakeDamage(float damage)
        {
            if (IsInvincible || IsDead)
                return;

            float preHealth = m_CurrentHealth;

            if (DamageModificationFunc != null)
            {
                damage = DamageModificationFunc(damage);
            }

            //0よりも低くなった場合、0を代入する　
            m_CurrentHealth = Mathf.Max(m_CurrentHealth - damage, 0f);

            float TakeDamageValue = m_CurrentHealth - preHealth;
           
            OnDamaged?.Invoke(TakeDamageValue);

            if (m_CurrentHealth <= 0.0f)
            {
                HandleDeath();
            }
        }

        public void SetDamageAdjustmentFunc(Func<float, float> func, float time)
        {
            DamageModificationFunc = func;
            m_DamageModificationTimer = time;
        }

        public void Kill()
        {
            m_CurrentHealth = 0f;

            OnDamaged?.Invoke(m_MaxHealth);

            HandleDeath();
        }

        void HandleDeath()
        {
            if (IsDead) return;

             IsDead = true;
             OnDie?.Invoke(this.gameObject);
        }

        public void AddMaxHealth(float health)
        {
            m_CurrentMaxHealth += health;

            //増加分、現在のHPもアップさせる。
            m_CurrentHealth += health;
        }

        public void RemoveMaxHealth()
        {
            float healthDiff = m_CurrentMaxHealth - m_MaxHealth;

            //増加分、現在のHPも減少させる。
            m_CurrentHealth -= healthDiff;

            //0.0f以下の場合、１だけ残す
            if (m_CurrentHealth <= 0.0f) m_CurrentHealth = 1.0f;

            m_CurrentMaxHealth = m_MaxHealth;
        }
    }
}
