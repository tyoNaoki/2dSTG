using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Unity.STG.UI;
using TMPro;
using App.BaseSystem.DataStores.ScriptableObjects.Status;

namespace Unity.STG.Game {
    public enum TitleState
    {
        Title,
        WeaponMenu,
        WeaponSelectMenu,
        Option,
        Num
    }

    public class TitleDirector : MonoBehaviour
    {
        private int m_SelectIndex;
        private int m_CurrentCanvasIndex;
        private TitleState m_TitleState;
        private float m_Delay = 0.3f;

        public Data_PlayerStatus PlayerStartStatus;
        public List<WeaponStatus> weaponStatuses;
        public List<Canvas> TitleCanvas;
        public Color SelectColor;
        public Color DefaultColor;

        public string GamePlaySceneName;

        private List<Button> m_ButtonsInCurrentState;
        private int m_SelectMaxIndexInCurrentState;
        private int m_SelectWeaponIndex;

        private void Start()
        {
            m_SelectIndex = 0;
            
            for (int i = 0; i < TitleCanvas.Count; i++)
            {
                var buttons = TitleCanvas[i].gameObject.GetComponentsInChildren<Button>();
                foreach (var button in buttons)
                {
                    button.onClick.AddListener(() => SelectButton());
                }
            }

            SetWeaponButtonInfos();

            ChangeState(TitleState.Title);
        }

        // Update is called once per frame
        void Update()
        {
            if (m_Delay > 0.0f)
            {
                m_Delay -= Time.deltaTime;
            }

            if (Input.GetKeyDown(KeyCode.DownArrow))
            {
                ChangeSelectIndex(m_SelectIndex + 1);
                return;
            }

            if (Input.GetKeyDown(KeyCode.UpArrow))
            {
                ChangeSelectIndex(m_SelectIndex - 1);
                return;
            }

            if (Input.GetKeyDown(KeyCode.Space))
            {
                SelectButton();
                return;
            }

            PointEnters();

            UpdateTextColor(m_SelectIndex);
        }

        void PointEnters()
        {
            // マウスの位置を取得
            Vector2 mousePosi = Input.mousePosition;

            for(int i = 0;i< m_ButtonsInCurrentState.Count;i++)
            {
                var rectTransform = m_ButtonsInCurrentState[i].GetComponent<RectTransform>();
                // ボタンがアタッチされているゲームオブジェクトの範囲を取得
                var localMousePosition = rectTransform.InverseTransformPoint(mousePosi);

                // ボタンの範囲内にマウスがあるかどうかを判定
                if (rectTransform.rect.Contains(localMousePosition))
                {
                    ChangeSelectIndex(i);
                }
            }
        }

        void ChangeSelectIndex(int index)
        {
            Mathf.Clamp(index,0,m_SelectMaxIndexInCurrentState);

            if (index != m_SelectIndex)
            {
                m_SelectIndex = index;
                AudioManager.Instance.PlayUISound("MenuSelect");
            }
        }

        void SelectButton()
        {
            if (m_Delay > 0.0f) return;

            switch (m_TitleState)
            {
                case TitleState.Title:
                    TitleMenuSelectButton(m_SelectIndex);
                    break;
                case TitleState.Option:
                    Debug.Log("Game is Option");
                    AudioManager.Instance.PlayUISound("MenuCancel02");
                    break;
                case TitleState.WeaponMenu:
                    WeaponMenuSelectButton(m_SelectIndex);
                    break;
                case TitleState.WeaponSelectMenu:
                    WeaponSelectMenuSelectButton(m_SelectIndex);
                    break;
            }
        }

        void ChangeState(TitleState state)
        {
            TitleCanvas[(int)m_TitleState].enabled = false;
            int index = (int)state;
            SetCurrentButtons(index);
            TitleCanvas[index].enabled = true;
            m_TitleState = state;
            m_SelectIndex = 0;
            m_Delay = 0.3f;
        }

        void SetCurrentButtons(int canvasIndex)
        {
            var buttons = TitleCanvas[canvasIndex].gameObject.GetComponentsInChildren<Button>();
            m_ButtonsInCurrentState = new List<Button>(buttons.Length);
            m_SelectMaxIndexInCurrentState = buttons.Length - 1;
            for (int i = 0; i < buttons.Length; i++)
            {
                m_ButtonsInCurrentState.Add(buttons[i]);
            }
        }

        void TitleMenuSelectButton(int index)
        { 
            switch(index)
            {
                case 0:
                    ChangeState(TitleState.WeaponMenu);
                    AudioManager.Instance.PlayUISound("MenuConfirm");
                    break;
                case 1:
                    AudioManager.Instance.PlayUISound("MenuConfirm");
                    OptionManager.OpenMenu(TitleCanvas[0]);
                    break;
                case 2:
                    Application.Quit();

                    //Editer確認用
                    Debug.Log("Game is exiting");
                    break;
                default:
                    Debug.Log("Not Set Up Button index " + index);
                    break;
            }
        }

        void WeaponMenuSelectButton(int index)
        {
            if (index < 0 || m_ButtonsInCurrentState.Count <= index) return;

            SetWeaponButtonInfo(index);
            ChangeState(TitleState.WeaponSelectMenu);
        }

        void WeaponSelectMenuSelectButton(int index)
        {
            if (index < 0 || m_ButtonsInCurrentState.Count <= index) return;

            if (index == 0)
            {
                PlayerStartStatus.StartingWeapons[0] = weaponStatuses[m_SelectWeaponIndex].prefab;
                SceneManager.LoadScene(GamePlaySceneName);
            }
            else
            {
                AudioManager.Instance.PlayUISound("MenuCancel02");
                ChangeState(TitleState.WeaponMenu);
            }
        }

        void SetWeaponButtonInfos()
        {
            var buttons = TitleCanvas[1].gameObject.GetComponentsInChildren<Button>();
            for(int i = 0;i<buttons.Length;i++)
            {
                buttons[i].GetComponentsInChildren<Image>()[1].sprite = weaponStatuses[i].WeaponIcon;
                buttons[i].GetComponentsInChildren<TextMeshProUGUI>()[0].text = weaponStatuses[i].Name;
                buttons[i].GetComponentsInChildren<TextMeshProUGUI>()[1].text = weaponStatuses[i].weaponDescription;
            }
        }

        void SetWeaponButtonInfo(int weaponIndex)
        {
            TitleCanvas[2].gameObject.GetComponentsInChildren<Image>()[1].sprite = weaponStatuses[weaponIndex].WeaponIcon;
            TitleCanvas[2].gameObject.GetComponentsInChildren<TextMeshProUGUI>()[0].text = weaponStatuses[weaponIndex].Name;
            TitleCanvas[2].gameObject.GetComponentsInChildren<TextMeshProUGUI>()[1].text = weaponStatuses[weaponIndex].weaponDescription;
            m_SelectWeaponIndex = weaponIndex;
        }

        void UpdateTextColor(int index)
        {
            for (int i = 0; i < m_ButtonsInCurrentState.Count; i++)
            {
                if (i == index)
                {
                    m_ButtonsInCurrentState[i].GetComponentInChildren<TextMeshProUGUI>().color = SelectColor;
                }
                else
                {
                    m_ButtonsInCurrentState[i].GetComponentInChildren<TextMeshProUGUI>().color = DefaultColor;
                }
            }
        }
    }
}
