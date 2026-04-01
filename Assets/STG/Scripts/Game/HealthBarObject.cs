using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;

namespace Unity.STG.Game
{
    public class HealthBarObject : MonoBehaviour
    {
        public Image HealthFillImage;
        public float DecreaseHPFillSpeed;

        Health m_Health;

        private void Start()
        {
            m_Health = GetComponent<Health>();
        }

        // Update is called once per frame
        void Update()
        {
            if (!HealthFillImage||!m_Health) return;

            if (m_Health.m_CurrentHealth < m_Health.m_CurrentMaxHealth)
            {
                HealthFillImage.enabled = true;
                DecreaseHPAnimation(m_Health.m_CurrentHealth / m_Health.m_CurrentMaxHealth);
            }
            else//HPが減っていない場合、体力バー非表示
            {
                HealthFillImage.enabled = false;
            }
            
        }

        void DecreaseHPAnimation(float currentAmount)
        {
            SetHPColor(currentAmount);
            if (HealthFillImage.fillAmount > currentAmount)
            {
                HealthFillImage.fillAmount -= Time.deltaTime * DecreaseHPFillSpeed;
                return;
            }

            HealthFillImage.fillAmount = currentAmount;
        }

        void SetHPColor(float currentAmount)
        {
            if (currentAmount > 0.5)
            {
                HealthFillImage.color = Color.green;
            }
            else
            {
                HealthFillImage.color = Color.red;
            }
        }
    }
}
