using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.STG.Game;
using Unity.STG.Item;

namespace Unity.STG.UI
{
    public class PopUpTextSpawner : MonoBehaviour
    {
        public enum TextType
        {
            PlayerDamage,
            EnemyDamage,
            Heal,
            Gold
        }

        [System.Serializable]
        public struct PopUpTextInfo
        {
            public string text;
            public Color textColor;
        }

        private static PopUpTextSpawner _instance;

        [SerializeField] int CreateNum;
        [SerializeField] PopUpText prefab;
        [Tooltip("0:プレイヤーのダメージ 1:敵のダメージ 2:ゴールド 3:回復量")]
        public List<PopUpTextInfo> PopUpTextInfos;

        private Dictionary<TextType, PopUpTextInfo> m_PopUpTextDict = new Dictionary<TextType, PopUpTextInfo>();
        private ActorManager m_ActorManager;

        public static PopUpTextSpawner Instance
        {
            get
            {
                if (_instance == null)
                {
                    // シーン内から検索（既存のインスタンスがない場合に限り）
                    _instance = FindObjectOfType<PopUpTextSpawner>();
                }
                return _instance;
            }
        }

        private void Start()
        {
            if (_instance == null)
            {
                _instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else if (_instance != this)
            {
                Destroy(gameObject);
            }

            m_ActorManager = GetComponentInParent<ActorManager>();
            m_ActorManager.CreateObjectPool(prefab.id, prefab.gameObject, new DropItemFactory(), CreateNum);
            m_PopUpTextDict[TextType.PlayerDamage] = PopUpTextInfos[0];
            m_PopUpTextDict[TextType.EnemyDamage] = PopUpTextInfos[1];
            m_PopUpTextDict[TextType.Gold] = PopUpTextInfos[2];
            m_PopUpTextDict[TextType.Heal] = PopUpTextInfos[3];
        }

        public void PopUpText(TextType textType,int value,Vector3 position)
        {
            PopUpText popUpText = m_ActorManager.Get(prefab.id).GetComponent<PopUpText>();

            //テキスト{}にvalue代入して表示させる
            string text = string.Format(m_PopUpTextDict[textType].text,value);
            popUpText.SetText(text, m_PopUpTextDict[textType].textColor);

            popUpText.transform.position = position;

            //位置から上に向かって数値を表示させる
            StartCoroutine(popUpText.FadeAndMoveUp());
        }
    }
}
