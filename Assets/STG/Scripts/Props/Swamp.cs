using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Tilemaps;
using Unity.STG.Game;
using Unity.STG.Player;

namespace Unity.STG.Props
{
    public class Swamp : MonoBehaviour
    {
        [SerializeField] private float DamageInterval = 0.2f;
        [SerializeField] private float Damage = 2.0f;

        private bool m_IsDamage = false; // ログ出力状態を管理
        private bool m_Active = true;
        private Health m_PlayerHealth;

        // Update is called once per frame
        void Update()
        {
            transform.position += GameDirector.Instance.CurrentStageScrollVelocity * Time.deltaTime;

            //画面外に行ったら削除
            if (transform.position.y + 1.0f < -GameDirector.Instance.m_MoveRange.y)
            {
                Destroy(this.gameObject);
                return;
            }
        }

        private void OnTriggerStay2D(Collider2D collision)
        {
            if (!m_Active||string.IsNullOrEmpty(collision.tag) || !collision.CompareTag("Player")) return;

            if (!m_IsDamage) // ログ出力中でない場合のみ開始
            {
                m_PlayerHealth = PlayerController.m_Player.GetComponent<Health>();
                StartCoroutine(TakeDamageRoutine());
            }
        }

        // 一定時間間隔でプレイヤーにダメージ
        private IEnumerator TakeDamageRoutine()
        {
            m_IsDamage = true;
            while (true) // 常にログを出し続ける
            {
                m_PlayerHealth.TakeDamage(Damage);
                yield return new WaitForSeconds(DamageInterval); // 指定した間隔を待機
            }
        }

        // 2Dトリガーコライダーを離れた場合にログ出力を停止
        private void OnTriggerExit2D(Collider2D other)
        {
            StopAllCoroutines();
            m_IsDamage = false; 
        }

        public void DisableDamage()
        {
            StopAllCoroutines();
            m_IsDamage = false;
            m_Active = false;
        }
    }
}
