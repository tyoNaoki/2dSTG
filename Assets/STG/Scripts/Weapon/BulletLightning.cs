using System;
using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using App.BaseSystem.DataStores.ScriptableObjects.Status;
using Unity.STG.Game;


namespace Unity.STG.Weapon
{
    public class BulletLightning : BulletBase
    {
        public GameObject lightningEffectPrefab; // 電撃エフェクト用プレハブ
        public float m_DetectionRadius { get; set; } // 電撃範囲
        public LayerMask m_DetectionLayer { get; set; }  // 検出対象のレイヤーマスク

        private float m_ChainDamage { get; set; }
        private float m_MaxChainDamage { get; set; }
        private float m_DamageDebuffDuration { get; set; }
        private float m_TakeDamagePercentage { get; set; }
        
        private int m_ChainEnemyMaxCount { get; set; }

        public float m_MaxLifeTime { get; set; }

        private BulletBase m_BulletBase;

        private float m_DefaultDamage = 0.0f;

        private bool m_CanTakeDamageDebuff = false;
        private const float DelayTime = 0.1f;

        protected override void Awake()
        {
            base.Awake();
            m_BulletBase = GetComponent<BulletBase>();
            m_BulletBase.OnInitialize += OnInitialize;
        }

        new void OnInitialize(WeaponController weaponController,BulletStatus status)
        {
            m_DefaultDamage = m_BulletDamage;
            if (status is LightningBulletStatus)
            {
                var lightning = status as LightningBulletStatus;
                m_DetectionRadius = lightning.DetectionRadius;
                m_DetectionLayer = lightning.DetectionLayer;
                m_ChainDamage = lightning.ChainDamage;
                m_MaxChainDamage = lightning.MaxChainDamage;
                m_ChainEnemyMaxCount = lightning.ChainEnemyMaxCount;
                m_CanTakeDamageDebuff = lightning.CanTakeDamageDebuff;
                m_DamageDebuffDuration = lightning.DamageDebuffDuration;
                m_TakeDamagePercentage = lightning.TakeDamagePercentage;
                m_MaxLifeTime = lightning.MaxLifeTime;
            }
            else {
                m_BulletBase.Release();
                return;
            }

            Invoke("ExecutePeriodicAction", DelayTime);
        }

        /*
        void Start()
        {
            // Coroutineを開始
            StartCoroutine(ExecutePeriodicAction());
        }
        */
        void ExecutePeriodicAction()
        {
            ApplyLightningEffect(transform.position);
            Invoke("Release", m_MaxLifeTime);
        }

        /*
        IEnumerator ExecutePeriodicAction()
        {
            
            while (true)
            {
                ApplyLightningEffect(transform.position);

                // 指定された間隔を待つ
                yield return new WaitForSeconds(m_LightningInterval);
            }
            
        }
        */

        // Update is called once per frame
        void Update()
        {
            transform.position = Owner.transform.position;
        }

        void ApplyLightningEffect(Vector2 position)
        {
            Collider2D[] hitColliders = Physics2D.OverlapCircleAll(position, m_DetectionRadius, m_DetectionLayer);
            List<GameObject> processedEnemies = new List<GameObject>();
            m_BulletDamage = m_DefaultDamage;

            foreach (Collider2D hitCollider in hitColliders)
            {
                if (hitCollider.gameObject.CompareTag("Enemy") && !processedEnemies.Contains(hitCollider.gameObject))
                {
                    if (!CanTakeDamage(hitCollider.gameObject)) continue;

                    //ダメージデバフを付与する
                    if (m_CanTakeDamageDebuff) TakeDamageDebuff(hitCollider.gameObject);

                    processedEnemies.Add(hitCollider.gameObject);
                    CreateLightningEffect(position, hitCollider.transform.position);
                    ChainLightning(hitCollider.transform.position, processedEnemies);
                }
            }
        }

        void ChainLightning(Vector2 position, List<GameObject> processedEnemies)
        {
            Collider2D[] hitColliders = Physics2D.OverlapCircleAll(position, m_DetectionRadius,m_DetectionLayer);

            foreach (Collider2D hitCollider in hitColliders)
            {
                if (hitCollider.gameObject.CompareTag("Enemy") && !processedEnemies.Contains(hitCollider.gameObject))
                {
                    float currentChainDamage = Mathf.Min(processedEnemies.Count * m_ChainDamage,m_MaxChainDamage);

                    m_BulletDamage = m_DefaultDamage +  currentChainDamage;

                    if (!CanTakeDamage(hitCollider.gameObject)) continue;

                    processedEnemies.Add(hitCollider.gameObject);
                    CreateLightningEffect(position, hitCollider.transform.position);

                    if (processedEnemies.Count < m_ChainEnemyMaxCount)
                    {
                        ChainLightning(hitCollider.transform.position, processedEnemies);
                    }

                }
            }
        }

        void CreateLightningEffect(Vector2 startPos, Vector2 endPos)
        {
            GameObject lightningEffect = Instantiate(lightningEffectPrefab, startPos, Quaternion.identity);
            LineRenderer lineRenderer = lightningEffect.GetComponent<LineRenderer>();
            lineRenderer.SetPosition(0, startPos);
            lineRenderer.SetPosition(1, endPos);
            lineRenderer.startWidth = 0.5f; // ラインの開始地点の太さを設定
            lineRenderer.endWidth = 0.5f;     // ラインの終了地点の太さを設定
            Destroy(lightningEffect, 0.1f); // エフェクトを一定時間後に削除
        }

        void TakeDamageDebuff(GameObject enemy)
        {
            enemy.GetComponent<Health>().SetDamageAdjustmentFunc(
                new Func<float, float>((damage) => damage * m_TakeDamagePercentage),
                m_DamageDebuffDuration
                );
        }

    }
}
