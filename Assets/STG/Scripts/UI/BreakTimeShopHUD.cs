using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.STG.Player;
using Unity.STG.Game;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;

namespace Unity.STG.UI
{
    [System.Serializable]
    public struct ShopButtonInfo
    {
        public Button button;
        public TextMeshProUGUI buttonNameText;
        public TextMeshProUGUI buttonText;
        public TextMeshProUGUI priceText;
        public Image icon;
    }

    public class BreakTimeShopHUD : MonoBehaviour
    {
        [Header("BreakTime")]
        public Canvas BreakTimeCanvas;

        private Vector3 PlayerPositionInBreakTime;

        public bool IsPlayerMovement { get; private set; }
        GameDirector m_GameDirector;
        ShopManager m_ShopManager;

        public List<ShopButtonInfo> ButtonList = new List<ShopButtonInfo>();
        public List<Button> RecallAndReturnButtons;

        public void StartBreakTime()
        {
            SetActiveInShopMenu(true);

            if (IsEnableButtonInfo())
            {
                m_ShopManager.OpenShopMenu();
                IsPlayerMovement = false;
            }
        }

        public void FinishBreakTime()
        {
            IsPlayerMovement = true;
            PlayerController.m_Player.PlayerIdleMovement(false);
            SetActiveInShopMenu(false);
            StartCoroutine(m_GameDirector.ChangeFloor());
        }

        // Start is called before the first frame update
        void Start()
        {
            PlayerPositionInBreakTime = new Vector3(0, 0, 0);

            m_GameDirector = GameDirector.Instance;
            m_ShopManager = GetComponentInParent<ShopManager>();

            if (!IsEnableButtonInfo())
            {
                Debug.LogError("ShopButton List have empty ButtonInfo!!");
            }
            else 
            {
                ButtonList[0].button.onClick.AddListener(m_ShopManager.OnTopButtonClick);
                ButtonList[1].button.onClick.AddListener(m_ShopManager.OnCenterButtonClick);
                ButtonList[2].button.onClick.AddListener(m_ShopManager.OnBottomButtonClick);
                RecallAndReturnButtons[0].onClick.AddListener(m_ShopManager.OnRecallButtonClick);
                RecallAndReturnButtons[1].onClick.AddListener(m_ShopManager.OnReturnButtonClick);
            }
        }

        // Update is called once per frame
        void Update()
        {
            if (GameDirector.Instance.CurrentGameState != GameState.BreakTime) return;
        }

        public void SetActiveInShopMenu(bool IsActive)
        {
            BreakTimeCanvas.enabled = IsActive;
        }

        public bool IsActiveInShopMenu()
        {
            return BreakTimeCanvas.enabled;
        }

        public bool IsSelectingReplaceItem()
        {
            return m_ShopManager.IsSelectingReplaceItem;
        }

        public void SetActiveInSelectingReplaceItemMenu(bool IsActive)
        {
            m_ShopManager.SetActiveCurrentInfo(IsActive);
        }

        private bool IsEnableButtonInfo()
        {
            for (int i = 0; i < 3; i++)
            {
                if (ButtonList[i].button== null) return false;
            }

            for (int i = 0; i < 2; i++)
            {
                if (RecallAndReturnButtons[i] == null) return false;
            }

            return true;
        }
        public void UpdateButtonNameText(int buttonIndex, string newText)
        {
            if (buttonIndex >= 0 && buttonIndex < ButtonList.Count)
            {
                ButtonList[buttonIndex].buttonNameText.text = newText;
            }
        }

        public void UpdateButtonText(int buttonIndex, string newText)
        {
            if (buttonIndex >= 0 && buttonIndex < ButtonList.Count)
            {
                ButtonList[buttonIndex].buttonText.text = newText;
            }
        }

        public void UpdateButtonPriceText(int buttonIndex, string newPrice)
        {
            if (buttonIndex >= 0 && buttonIndex < ButtonList.Count)
            {
                ButtonList[buttonIndex].priceText.text = newPrice;
            }
        }

        public void UpdateButtonPriceColor(int buttonIndex, Color color)
        {
            if (buttonIndex >= 0 && buttonIndex < ButtonList.Count)
            {
                ButtonList[buttonIndex].priceText.color = color;
            }
        }

        public void UpdateButtonItemIcon(int buttonIndex, Sprite newIcon)
        {
            if (buttonIndex >= 0 && buttonIndex < ButtonList.Count)
            {
                if (newIcon == null)
                {
                    ButtonList[buttonIndex].icon.enabled = false;
                    return;
                }

                ButtonList[buttonIndex].icon.sprite = newIcon;
                ButtonList[buttonIndex].icon.enabled = true;
            }
        }

        public void SetActiveShopButton(int buttonIndex,bool active)
        {
            if (buttonIndex >= 0 && buttonIndex < ButtonList.Count)
            {
                ButtonList[buttonIndex].button.gameObject.SetActive(active);
            }
        }
        public void SetActiveRecallAndReturnButton(bool active)
        {
            if (RecallAndReturnButtons[0] == null || RecallAndReturnButtons[1] == null) return;

            RecallAndReturnButtons[0].gameObject.SetActive(active);
            RecallAndReturnButtons[1].gameObject.SetActive(active);
        }
    }
}