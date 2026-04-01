using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Unity.STG.Game;
using UnityEngine.SceneManagement;
using TMPro;
using Unity.STG.Player;

namespace Unity.STG.UI
{
    public class PauseManager : MonoBehaviour
    {
        public enum PauseState
        {
            Play,
            Option,
            ReturnTitle,
            ExitGame,
            Num
        }

        private bool isPaused = false;
        private float m_Delay = 1.0f;

        [Header("ポーズテキスト情報")]
        public Canvas pauseMenu; 
        public List<Button> PauseMenuTexts;
        public Color SelectColor;
        public Color DefaultColor;

        private int m_SelectIndex;
        private PauseState m_PauseState;
        private BreakTimeShopHUD m_BreakTimeShopHUD;

        private void Start()
        {
            for (int i = 0; i < PauseMenuTexts.Count; i++)
            {
                var button = PauseMenuTexts[i];
                int index = i;

                button.onClick.AddListener(() => SelectState());
            }

            m_BreakTimeShopHUD = FindObjectOfType<BreakTimeShopHUD>();
        }

        // Update is called once per frame
        void Update()
        {
            //ゲームオーバー、クリアの時はポーズをできない状態にする
            if (GameDirector.Instance.CurrentGameState == GameState.GameFinish)
            {
                if (isPaused)
                {
                    ResumeGame();
                }

                return;
            }

            if (isPaused && !pauseMenu.enabled) return;

            if (Input.GetKeyDown(KeyCode.Escape)||Input.GetKeyDown(KeyCode.P))
            {
                if (isPaused)
                {
                    ResumeGame();
                }
                else
                {
                    PauseGame();
                }

                return;
            }

            if (!isPaused) return;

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

        public void PauseGame()
        {
            pauseMenu.enabled = true;

            if (GameDirector.Instance.CurrentGameState == GameState.BreakTime &&
                m_BreakTimeShopHUD.IsActiveInShopMenu())
            {
                m_BreakTimeShopHUD.SetActiveInShopMenu(false);

                if (m_BreakTimeShopHUD.IsSelectingReplaceItem())
                {
                    m_BreakTimeShopHUD.SetActiveInSelectingReplaceItemMenu(false);
                }
            }

            AudioManager.Instance.PlayUISound("MenuOpen");

            PlayerInputHandler.s_InputHandler.m_CanInput = false;
            m_SelectIndex = 0;
            m_PauseState = PauseState.Play;
            m_Delay = 5.0f;
            isPaused = true;
            Time.timeScale = 0f;
        }

        public void ResumeGame()
        {
            if (m_Delay > 0.0f) return;

            pauseMenu.enabled = false;
            if (GameDirector.Instance.CurrentGameState == GameState.BreakTime &&
                !m_BreakTimeShopHUD.IsActiveInShopMenu()&& !m_BreakTimeShopHUD.IsPlayerMovement)
            {
                m_BreakTimeShopHUD.SetActiveInShopMenu(true);

                if (m_BreakTimeShopHUD.IsSelectingReplaceItem())
                {
                    m_BreakTimeShopHUD.SetActiveInSelectingReplaceItemMenu(true);
                    
                }
            }

            PlayerInputHandler.s_InputHandler.m_CanInput = true;
            Time.timeScale = 1f;
            AudioManager.Instance.PlayUISound("MenuClose");
            isPaused = false;
        }

        void PointEnters()
        {
            // マウスの位置を取得
            Vector2 mousePosi = Input.mousePosition;

            for (int i = 0; i < PauseMenuTexts.Count; i++)
            {
                var rectTransform = PauseMenuTexts[i].GetComponent<RectTransform>();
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
            Mathf.Clamp(index, 0, ((int)PauseState.Num));

            if (index != m_SelectIndex)
            {
                m_SelectIndex = index;
                AudioManager.Instance.PlayUISound("MenuSelect");
            }
        }

        void SelectState()
        {
            if (m_Delay > 0.0f) return;

            m_PauseState = (PauseState)m_SelectIndex;

            switch (m_PauseState)
            {
                case PauseState.Play:
                    ResumeGame();
                    break;
                case PauseState.Option:
                    AudioManager.Instance.PlayUISound("MenuConfirm");
                    m_SelectIndex = 0;
                    m_Delay = 5.0f;
                    OptionManager.OpenMenu(pauseMenu);
                    break;
                case PauseState.ReturnTitle:
                    ResumeGame();
                    SceneManager.LoadScene(GameDirector.Instance.TitleSceneName);
                    break;
                case PauseState.ExitGame:
                    Application.Quit();
                    Debug.Log("Game is ExitGame");
                    break;
            }
        }

        void UpdateTextColor(int index)
        {
            for (int i = 0; i < PauseMenuTexts.Count; i++)
            {
                if (i == index)
                {
                    PauseMenuTexts[i].GetComponentInChildren<TextMeshProUGUI>().color = SelectColor;
                }
                else
                {
                    PauseMenuTexts[i].GetComponentInChildren<TextMeshProUGUI>().color = DefaultColor;
                }
            }
        }
    }
}
