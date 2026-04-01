using UnityEngine;
using Unity.STG.Enemy;

namespace App.BaseSystem.DataStores.ScriptableObjects.Status
{
    /// <summary>
    /// ステータスを持つ敵
    /// </summary>
    [CreateAssetMenu(menuName = "ScriptableObject/Data/EnemyStatus")]
    public class StatusData : BaseData
    {
        [Header("コンポーネント情報")]
        [SerializeField]
        private Sprite Sprite;
        public Sprite sprite => Sprite;

        [SerializeField]
        private Vector2 SpriteSize;
        public Vector2 spriteSize => SpriteSize;

        [SerializeField]
        private float ColliderSize;
        public float colliderSize => ColliderSize;

        [SerializeField]
        private Vector2 ColliderOffset;
        public Vector2 colliderOffset => ColliderOffset;

        [SerializeField]
        private RuntimeAnimatorController AnimController;
        public RuntimeAnimatorController animController => AnimController;

        [SerializeField]
        private Vector2 HealthBarSize;
        public Vector2 healthBarSize => HealthBarSize;

        [SerializeField]
        private Vector2 HealthBarOffset;
        public Vector2 healthBarOffset => HealthBarOffset;

        [Header("基礎ステータス")]
        [SerializeField]
        private EnemyType enemyType;
        public EnemyType EnemyType => enemyType;

        [SerializeField]
        private float maxHp = 1.0f;
        public float MaxHp => maxHp;

        [SerializeField]
        private float hpLevelUpValue = 0.0f;
        public float HpLevelUpValue => hpLevelUpValue;

        [SerializeField]
        private int score = 0;
        public int Score => score;

        [SerializeField]
        private int scoreLevelUpValue = 0;
        public int ScoreLevelUpValue => scoreLevelUpValue;

        [SerializeField]
        private int coinExp = 0;
        public int CoinExp => coinExp;

        [SerializeField]
        private int coinExpLevelUpValue = 0;
        public int CoinExpLevelUpValue => coinExpLevelUpValue;

        [SerializeField]
        private float speed = 0.0f;
        public float Speed => speed;

        [SerializeField]
        private float collisionDamage = 0.0f;
        public float CollisionDamage => collisionDamage;

        [SerializeField]
        private float collisionDamageLevelUpValue = 0.0f;
        public float CollisionDamageLevelUpValue => collisionDamageLevelUpValue;

        void OnValidate()
        {
            maxHp = (maxHp > 0.0f) ? maxHp : 1.0f;
            hpLevelUpValue = (hpLevelUpValue >= 0.0f) ? hpLevelUpValue : 0.0f;
            score = (score > 0) ? score : 0;
            speed = (speed >= 0.0f) ? speed : 0.0f;
            collisionDamage = (collisionDamage >= 0.0f) ? collisionDamage : 0.0f;
            collisionDamageLevelUpValue = (collisionDamageLevelUpValue >= 0.0f) ? collisionDamageLevelUpValue : 0.0f;
        }
    }
}
