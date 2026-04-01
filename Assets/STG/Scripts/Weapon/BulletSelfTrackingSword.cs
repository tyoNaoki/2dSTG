using UnityEngine;
using Unity.STG.Utiles;
using Unity.STG.Player;
using Unity.STG.Game;
using App.BaseSystem.DataStores.ScriptableObjects.Status;

namespace Unity.STG.Weapon
{
    public class BulletSelfTrackingSword : BulletBase
    {
        public Vector2 SelfTrackingRadiusRange { get; set; }
        public float GenerateTime { get; set; }

        private BulletBase m_BulletBase;

        private Vector2 m_SelfTrackingRadius;

        private GameObject m_Owner;

        private CircleCollider2D m_Collider;
        private SpriteRenderer m_Sprite;

        bool m_IsGenerate;
        bool m_IsFoundEnemy;
        bool m_IsDestroy = false;

        private GameObject m_Target;

        private float m_CurrentGenerateTime;

        private WeaponController m_Weapon;

        private BulletType m_BulletType;

        protected override void Awake()
        {
            base.Awake();
            m_Sprite = GetComponent<SpriteRenderer>();
            m_Collider = GetComponent<CircleCollider2D>();
            m_BulletBase = GetComponent<BulletBase>();
            m_BulletBase.OnInitialize += OnInitialize;
        }

        new void OnInitialize(WeaponController controller, BulletStatus status)
        {
            if (status is not SelfTrackingBulletStatus)
            {
                m_BulletBase.Release();
                return;
            }
                
            var selfTracking = status as SelfTrackingBulletStatus;
            SelfTrackingRadiusRange = selfTracking.TrackingRadiusRange;
            GenerateTime = selfTracking.GenerateTime;

            m_SelfTrackingRadius = new Vector2(Random.Range(-SelfTrackingRadiusRange.x, SelfTrackingRadiusRange.x), Random.Range(0.2f, 0.2f + SelfTrackingRadiusRange.y));

            m_Owner = controller.Owner;
            m_Weapon = controller;

            m_BulletType = controller.CurrentBulletType;

            // 後方の位置を計算
            transform.position = CalcPosition();

            m_BulletBase.m_Velocity = new Vector3();

            m_IsFoundEnemy = false;
            m_IsDestroy = false;
            
            m_Collider.enabled = false;
            m_Sprite.enabled = false;

            m_CurrentGenerateTime = GenerateTime;
            m_IsGenerate = false;
        }

        void Update()
        {
            if (!m_Owner||m_IsDestroy) return;

            //攻撃する敵を未選択
            if (!m_IsFoundEnemy)
            {
                // 後方の位置を計算
                transform.position = CalcPosition();

                //生成中
                if (!m_IsGenerate)
                {
                    if (m_CurrentGenerateTime <= 0.0f)
                    {
                        m_IsGenerate = true;
                        m_Sprite.enabled = true;
                        OnPlaySound(BulletSoundType.Generate);
                        return;
                    }

                    m_CurrentGenerateTime -= Time.deltaTime;
                    return;
                }

                //周囲に敵がいない
                if (m_Weapon.m_DetectionEnemies == null) return;

                //周囲の敵から攻撃範囲内でランダムに一体を選択する
                m_Target = DetectEnemy(m_Weapon.m_DetectionEnemies);

                //一体に向かっての角度、コリジョンの設定
                if (m_Target)
                {
                    Vector3 direction = m_Target.transform.position - transform.position;
                    float targetAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90.0f;
                    transform.rotation = Quaternion.Euler(new Vector3(0, 0, targetAngle));
                    m_Collider.enabled = true;
                    m_IsFoundEnemy = true;
                    OnPlaySound(BulletSoundType.Attack);
                }

                return;
            }
            else//選択した敵に向かって移動
            {
                m_Velocity = transform.up * m_BulletBase.m_BulletSpeed;
                transform.position += m_Velocity * Time.deltaTime;
            }

            //画面外に出た場合、プールに返却
            if (transform.position.x > GameDirector.Instance.m_MoveRange.x ||
                transform.position.x < -GameDirector.Instance.m_MoveRange.x ||
                transform.position.y > GameDirector.Instance.m_MoveRange.y ||
                transform.position.y < -GameDirector.Instance.m_MoveRange.y
                )
            {
                Release();
                return;
            }
        }

        //衝突検知
        private void OnTriggerEnter2D(Collider2D collider)
        {
            if (m_IsDestroy) return;

            if (CanTakeDamage(collider.gameObject))
            {
                if (m_BulletType != BulletType.Penetration)
                {
                    SetTriggerOrRelease(m_Animator,"Hit");
                    m_IsDestroy = true;
                }
            }
        }

        //生成位置計算(プレイヤーに周囲から指定した距離でランダムな位置)
        public Vector3 CalcPosition()
        {
            //角度計算
            Vector3 direction = Camera.main.ScreenToWorldPoint(PlayerController.MousePosition) - m_Owner.transform.position;
            float radians = Mathf.Atan2(direction.y, direction.x) - Mathf.PI / 2.0f;
            float backRadians = radians + Mathf.PI / 2.0f;

            //後方のオフセット計算
            Vector3 horizontalOffset = new Vector3(Mathf.Cos(backRadians), Mathf.Sin(backRadians), 0) * -m_SelfTrackingRadius.y;
            // 左右のオフセットを計算
            Vector3 widthOffset = new Vector3(Mathf.Cos(radians), Mathf.Sin(radians), 0) * m_SelfTrackingRadius.x;

            return m_Owner.transform.position + horizontalOffset + widthOffset;
        }

        //攻撃範囲内の敵からランダムに一体を選択する
        GameObject DetectEnemy(Collider2D[] detectEnemies)
        {
            float shortestDistance = Mathf.Infinity;

            Collider2D[] enemies = detectEnemies;

            // アクティブな敵のみ
            GameObject closetEnemy = null;
            foreach (Collider2D enemy in enemies)
            {
                if (!enemy.gameObject.CompareTag("Enemy") || !enemy.gameObject.activeInHierarchy) continue;

                float distanceToEnemy = Vector3.Distance(transform.position, enemy.transform.position);
                if (distanceToEnemy < shortestDistance)
                {
                    shortestDistance = distanceToEnemy;
                    closetEnemy = enemy.gameObject;
                }
            }

            return closetEnemy;
        }
    }
}
