using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Unity.STG.Game;
using Unity.STG.Player;
using UnityEngine.SceneManagement;
using App.BaseSystem.DataStores.ScriptableObjects.Status;
using TMPro;

namespace Unity.STG.UI
{
    public class GameOverManager : MonoBehaviour
    {
        public enum GameOverState
        {
            ReturnTitle,
            ExitGame,
            Num
        }

        [Header("GameOver")]
        public Canvas GameOverHUD;
        public TextMeshProUGUI GameMessage;
        public TextMeshProUGUI scoreText;
        public List<Image> WeaponsIcons;
        public List<Image> AccessoryIcons;
        public List<Button> GameOverMenuButtons;
        public Color SelectColor;
        public Color DefaultColor;

        private int m_SelectIndex = 0;
        private float m_Delay = 1.0f;

        // Start is called before the first frame update
        private void OnEnable()
        {
            for (int i = 0; i < GameOverMenuButtons.Count; i++)
            {
                var button = GameOverMenuButtons[i];
                int index = i;

                button.onClick.AddListener(() => SelectState());
            }

            scoreText.text = PlayerController.m_Player.CurrentScore.ToString();

            var weaponDataStore = FindObjectOfType<WeaponDataStore>();
            var weapons = PlayerController.m_Player.GetComponent<WeaponManager>().GetAllWeapon();
            for (int i = 0; i < WeaponsIcons.Count; i++)
            {
                if (weapons[i] == null)
                {
                    WeaponsIcons[i].enabled = false;
                    continue;
                }

                var weapon = weaponDataStore.FindWithId(weapons[i].WeaponID);
                WeaponsIcons[i].sprite = weapon.WeaponIcon;
            }

            var accessories = PlayerController.m_Player.GetAllAccessory();
            for (int i = 0; i < AccessoryIcons.Count; i++)
            {
                if (accessories[i] == null)
                {
                    AccessoryIcons[i].enabled = false;
                    continue;
                }

                var Accessory = accessories[i].itemData;
                AccessoryIcons[i].sprite = Accessory.itemIcon;
            }

            GameOverHUD.enabled = true;
        }

        // Update is called once per frame
        void Update()
        {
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

            for (int i = 0; i < GameOverMenuButtons.Count; i++)
            {
                var rectTransform = GameOverMenuButtons[i].GetComponent<RectTransform>();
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
            Mathf.Clamp(index, 0, ((int)GameOverState.Num));

            if (index != m_SelectIndex)
            {
                m_SelectIndex = index;
                AudioManager.Instance.PlayUISound("MenuSelect");
            }
        }

        void SelectState()
        {
            if (m_Delay > 0.0f) return;

            GameOverState state = (GameOverState)m_SelectIndex;

            switch (state)
            {
                case GameOverState.ReturnTitle:
                    GameOverHUD.enabled = false;
                    AudioManager.Instance.PlayUISound("MenuConfirm");
                    SceneManager.LoadScene(GameDirector.Instance.TitleSceneName);
                    break;
                case GameOverState.ExitGame:
                    Application.Quit();
                    Debug.Log("Game is ExitGame");
                    break;
            }
        }

        void UpdateTextColor(int index)
        {
            for (int i = 0; i < GameOverMenuButtons.Count; i++)
            {
                if (i == index)
                {
                    GameOverMenuButtons[i].GetComponentInChildren<TextMeshProUGUI>().color = SelectColor;
                }
                else
                {
                    GameOverMenuButtons[i].GetComponentInChildren<TextMeshProUGUI>().color = DefaultColor;
                }
            }
        }

        public void
            UpdateGameMessage(string text)
        {
            if (!GameMessage) return;

            GameMessage.text = text;
        }
    }
}
