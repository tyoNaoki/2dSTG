using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.STG.Game;
using System.Linq;

namespace Unity.STG.UI
{
    public class OptionManager : MonoBehaviour
    {
        public enum OptionState
        {
            SoundControll,
            Cregit,
            OptionMenu,
            Num
        }

        [SerializeField] Color[] selectColors = new Color[2];
        [SerializeField] Button[] buttons = new Button[3];


        private Canvas[] canvases = null;
        
        private const float FirstDelay = 5.0f;

        private int m_SelectIndex = 0;
        private float m_Delay;
        
        private static Canvas m_PreMenu;
        private static Canvas optionCanvas;
        private OptionState m_CurrentState;
        

        // Start is called before the first frame update
        void Start()
        {
            m_Delay = FirstDelay;
            m_CurrentState = OptionState.SoundControll;

            optionCanvas = GetComponent<Canvas>();
            canvases = GetComponentsInChildren<Canvas>().Where(canvas => canvas.gameObject != this.gameObject).ToArray();
        }

        public static void OpenMenu(Canvas canvas)
        {
            m_PreMenu = canvas;
            m_PreMenu.enabled = false;
            optionCanvas.enabled = true;
        }

        private void CloseMenu()
        {
            m_Delay = FirstDelay;
            m_SelectIndex = 0;
            m_CurrentState = OptionState.SoundControll;
            optionCanvas.enabled = false;
            m_PreMenu.enabled = true;
        }

        private void Update()
        {
            if (!optionCanvas.enabled) return;

            if (m_Delay > 0.0f)
            {
                m_Delay -= Time.fixedDeltaTime;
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
                SelectState();
                return;
            }

            PointEnters();

            UpdateTextColor(m_SelectIndex);
        }

        void PointEnters()
        {
            // マウスの位置を取得
            Vector2 mousePosi = Input.mousePosition;

            for (int i = 0; i < buttons.Length; i++)
            {
                if (!buttons[i].gameObject.activeSelf) continue;

                var rectTransform = buttons[i].GetComponent<RectTransform>();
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
            Mathf.Clamp(index, 0, ((int)buttons.Length));

            if (index != m_SelectIndex)
            {
                m_SelectIndex = index;
                AudioManager.Instance.PlayUISound("MenuSelect");
            }
        }

        public void SelectState()
        {
            if (m_Delay > 0.0f) return;

            OptionState state = (OptionState)m_SelectIndex;

            switch (state)
            {
                case OptionState.SoundControll:
                    AudioManager.Instance.PlayUISound("MenuConfirm");
                    OpenSubMenu(0);
                    break;
                case OptionState.Cregit:
                    AudioManager.Instance.PlayUISound("MenuConfirm");
                    OpenSubMenu(1);
                    break;
                case OptionState.OptionMenu:
                    AudioManager.Instance.PlayUISound("MenuCancel01");
                    OptionMenu();
                    break;
            }

            m_CurrentState = state;
        }

        void UpdateTextColor(int index)
        {

            for (int i = 0; i < buttons.Length; i++)
            {
                if (i == index)
                {
                    buttons[i].GetComponentInChildren<TextMeshProUGUI>().color = selectColors[0];
                }
                else
                {
                    buttons[i].GetComponentInChildren<TextMeshProUGUI>().color = selectColors[1];
                }
            }
        }

        void OpenSubMenu(int index)
        {
            canvases[index].enabled = true;
            buttons[0].gameObject.SetActive(false);
            buttons[1].gameObject.SetActive(false);
            m_SelectIndex = 2;
        }

        void CloseSubMenu(int index)
        {
            canvases[index].enabled = false;
            buttons[0].gameObject.SetActive(true);
            buttons[1].gameObject.SetActive(true);
            m_SelectIndex = 0;
        }

        void OptionMenu()
        {
            switch (m_CurrentState)
            {
                case OptionState.SoundControll:
                    CloseSubMenu(0);
                    break;
                case OptionState.Cregit:
                    CloseSubMenu(1);
                    break;
                case OptionState.OptionMenu:
                    CloseMenu();
                    break;
            }
        }
    }
}
