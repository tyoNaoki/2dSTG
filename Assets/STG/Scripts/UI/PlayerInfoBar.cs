using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Unity.STG.Game;
using Unity.STG.Player;
using Unity.STG.Weapon;
using Unity.STG.Item;
using UnityEngine.Events;
using TMPro;
using System.Collections;

namespace Unity.STG.UI
{
    [System.Serializable]
    public struct ItemInfo
    {
        public ShopType Type;
        public Canvas ParentCanvas;
        public List<GameObject> Item;
        public Button Cancel;
    }

    public class PlayerInfoBar : MonoBehaviour
    {
        [Tooltip("HP表示の残量")]
        public Image HealthFillImage;   

        public TextMeshProUGUI HpText;
        public TextMeshProUGUI GoldText;
        public TextMeshProUGUI ScoreText;
        public TextMeshProUGUI GameMessage;
        public TextMeshProUGUI NextRoundText;
        public Sprite EmptyIcon;

        public List<Image> AccessoryIconSpaces;

        public List<Image> WeaponIconSpaces;

        public float DecreaseHPFillSpeed;

        Health m_PlayerHealth;

        PlayerController m_Player;

        WeaponManager m_WeaponM;

        public List<ItemInfo> Infos;

        public Image FlashHUDImage;

        private ItemInfo m_CurrentInfo;

        // Start is called before the first frame update
        void Start()
        {
            m_Player = PlayerController.m_Player;
            m_WeaponM = m_Player.GetComponent<WeaponManager>();
            m_PlayerHealth = m_Player.GetComponent<Health>();
        }

        // Update is called once per frame
        void Update()
        {
            // update health bar value
            if (!HealthFillImage || !HpText || !GoldText || !ScoreText) return;

            DecreaseHPAnimation(m_PlayerHealth.m_CurrentHealth / m_PlayerHealth.m_CurrentMaxHealth);

            HpText.text = m_PlayerHealth.m_CurrentHealth + " / " + m_PlayerHealth.m_CurrentMaxHealth;

            GoldText.text = m_Player.CurrentGold.ToString();

            ScoreText.text = m_Player.CurrentScore.ToString();

            UpdatePlayerCurrentAccessoyIcons();
            UpdatePlayerCurrentWeaponIcons();
        }

        void DecreaseHPAnimation(float currentAmount)
        {
            if (HealthFillImage.fillAmount > currentAmount)
            {
                HealthFillImage.fillAmount -= Time.deltaTime * DecreaseHPFillSpeed;
                return;
            }

            HealthFillImage.fillAmount = currentAmount;
        }

        public IEnumerator FlashScreen(int flashCount, float flashDuration, Color flashColor,string soundID = null)
        {
            FlashHUDImage.enabled = true;

            for (int i = 0; i < flashCount; i++)
            {
                //フェードイン
                yield return StartCoroutine(FadeIn(flashDuration / 2, flashColor));
                if (!string.IsNullOrEmpty(soundID))
                {
                    AudioManager.Instance.PlayUISound(soundID);
                }
                
                // フェードアウト
                yield return StartCoroutine(FadeOut(flashDuration / 2));
            }

            FlashHUDImage.enabled = false;

        }

        public IEnumerator FadeIn(float duration, Color fadeColor)
        {
            float elapsedTime = 0f;

            if (FlashHUDImage == null)
            {
                yield break;
            }

            FlashHUDImage.enabled = true;

            while (elapsedTime < duration)
            {
                elapsedTime += Time.deltaTime;
                float alpha = Mathf.Lerp(0, 1, elapsedTime / duration);
                FlashHUDImage.color = new Color(fadeColor.r, fadeColor.g, fadeColor.b, alpha);
                yield return null;
            }
        }

        public IEnumerator FadeOut(float duration)
        {
            float elapsedTime = 0f;

            if (FlashHUDImage == null)
            {
                yield break;
            }

            while (elapsedTime < duration)
            {
                elapsedTime += Time.deltaTime;
                float alpha = Mathf.Lerp(1, 0, elapsedTime / duration);
                FlashHUDImage.color = new Color(FlashHUDImage.color.r, FlashHUDImage.color.g, FlashHUDImage.color.b, alpha);
                yield return null;
            }

            FlashHUDImage.enabled = false;
        }

        

        public IEnumerator ViewGameMessage(float duration,string message)
        {
            float elapsedTime = 0f;

            GameMessage.enabled = true;
            GameMessage.text = message;

            while (elapsedTime < duration)
            {
                elapsedTime += Time.deltaTime;
                yield return null;
            }
            GameMessage.enabled = false;

        }

        public void SetActiveNextRoundText(bool IsActive)
        {
            if (!NextRoundText) return;

            NextRoundText.enabled = IsActive;
            
        }

        public void SetTextInNextRoundText(string message)
        {
            SetActiveNextRoundText(true);

            NextRoundText.text = "次は" + message;
        }

        public void ViewCurrentAccessoryInfos(bool IsButtonActive, ShopManager shopManager)
        {
            m_CurrentInfo = GetInfo(ShopType.Accessory);

            if (m_CurrentInfo.ParentCanvas == null) return;

            var accessories = m_Player.GetAllAccessory();

            if (m_CurrentInfo.Item.Count < accessories.Count) return;

            for (int i = 0; i < accessories.Count; i++)
            {
                if (accessories[i] == null)
                {
                    UpdateButtonInfo(m_CurrentInfo.Item[i].gameObject,
                        "",
                        "EMPTY",
                        null
                        );
                }
                else
                {
                    UpdateButtonInfo(m_CurrentInfo.Item[i].gameObject,
                        accessories[i].itemData.Name,
                        accessories[i].itemData.itemDescription,
                        accessories[i].itemData.itemIcon
                        );
                }

                if (IsButtonActive)
                {
                    int index = i;
                    m_CurrentInfo.Item[i].gameObject.GetComponent<Button>().onClick.AddListener(() => shopManager.ItemButtonClicked(index));
                }
            }

            if (IsButtonActive)
            {
                m_CurrentInfo.Cancel.enabled = true;
                m_CurrentInfo.Cancel.onClick.AddListener(() => shopManager.ItemButtonClicked(-2));
            }

            m_CurrentInfo.ParentCanvas.enabled = true;
        }

        public void ViewCurrentWeaponInfos(bool IsButtonActive, ShopManager shopManager, bool IsMainWeapon)
        {
            m_CurrentInfo = GetInfo(ShopType.Weapon);

            if (m_CurrentInfo.ParentCanvas == null) return;

            var weapons = m_Player.GetComponent<WeaponManager>().GetAllWeapon();

            if (m_CurrentInfo.Item.Count < weapons.Length) return;

            if (IsMainWeapon)
            {
                ViewMainWeapon(weapons, m_CurrentInfo, IsButtonActive, shopManager);
            }
            else
            {
                ViewSubWeapon(weapons, m_CurrentInfo, IsButtonActive, shopManager);
            }

            if (IsButtonActive)
            {
                m_CurrentInfo.Cancel.enabled = true;
                m_CurrentInfo.Cancel.onClick.AddListener(() => shopManager.ItemButtonClicked(-2));
            }

            m_CurrentInfo.ParentCanvas.enabled = true;
        }

        void ViewMainWeapon(WeaponController[] weapons, ItemInfo info, bool IsButtonActive, ShopManager shopManager)
        {
            for (int i = 0; i < 2; i++)
            {
                if (weapons[i] == null)
                {
                    UpdateButtonInfo(info.Item[i],
                        "",
                        "EMPTY",
                        null
                        );
                }
                else
                {
                    UpdateButtonInfo(info.Item[i],
                        weapons[i].m_Status.Name,
                        weapons[i].m_Status.weaponDescription,
                        weapons[i].m_Status.WeaponIcon
                        );
                }

                if (IsButtonActive)
                {
                    int index = i;
                    info.Item[i].gameObject.GetComponent<Button>().onClick.AddListener(() => shopManager.ItemButtonClicked(index));
                }

                info.Item[i].gameObject.SetActive(true);
            }

            for (int i = 2; i < weapons.Length; i++)
            {
                info.Item[i].gameObject.SetActive(false);
            }
        }

        void ViewSubWeapon(WeaponController[] weapons, ItemInfo info, bool IsButtonActive, ShopManager shopManager)
        {
            for (int i = 2; i < weapons.Length; i++)
            {
                if (weapons[i] == null)
                {
                    UpdateButtonInfo(info.Item[i],
                        "",
                        "EMPTY",
                        null
                        );
                }
                else
                {
                    UpdateButtonInfo(info.Item[i],
                        weapons[i].m_Status.Name,
                        weapons[i].m_Status.weaponDescription,
                        weapons[i].m_Status.WeaponIcon
                        );
                }

                if (IsButtonActive)
                {
                    int index = i;
                    info.Item[i].gameObject.GetComponent<Button>().onClick.AddListener(() => shopManager.ItemButtonClicked(index));
                }

                info.Item[i].gameObject.SetActive(true);
            }

            for (int i = 0; i < 2; i++)
            {
                info.Item[i].gameObject.SetActive(false);
            }
        }

        public void CloseViewCurrentInfos(ShopType shopType)
        {
            var info = GetInfo(shopType);

            if (info.ParentCanvas == null) return;

            RemoveButtonListeners(shopType);
            info.ParentCanvas.enabled = false;
            m_CurrentInfo = default;
            return;
        }

        ItemInfo GetInfo(ShopType shopType)
        {
            foreach (var info in Infos)
            {
                if (info.Type == shopType)
                {
                    return info;
                }
            }
            return default;
        }

        void UpdateButtonInfo(GameObject button, string name, string description,Sprite itemIcon)
        {
            var texts = button.GetComponentsInChildren<TextMeshProUGUI>();
            texts[0].text = name;
            texts[1].text = description;

            var images = button.GetComponentsInChildren<Image>();
            if (itemIcon != null)
            {
                images[1].sprite = itemIcon;
                images[1].enabled = true;
            }
            else
            {
                images[1].enabled = false;
            }
        }

        void RemoveButtonListeners(ShopType shopType)
        {
            var info = GetInfo(shopType);

            foreach (var button in info.Item)
            {
                button.gameObject.GetComponent<Button>().onClick.RemoveAllListeners();
            }

            if (info.Cancel.isActiveAndEnabled)
            {
                info.Cancel.onClick.RemoveAllListeners();
                info.Cancel.enabled = false;
            }
        }

        public void SetActiveCurrentInfo(bool IsActive)
        {
            m_CurrentInfo.ParentCanvas.enabled = IsActive;
        }

        void UpdatePlayerCurrentAccessoyIcons()
        {
            var accessories = m_Player.GetAllAccessory();
            for (int i = 0; i < accessories.Count; i++)
            {
                if (i >= AccessoryIconSpaces.Count) return;

                if (accessories[i] == null)
                {
                    AccessoryIconSpaces[i].sprite = EmptyIcon;
                    continue;
                }

                AccessoryIconSpaces[i].sprite = accessories[i].itemData.itemIcon;
            }
        }

        void UpdatePlayerCurrentWeaponIcons()
        {
            var weapons = m_WeaponM.GetAllWeapon();
            for (int i = 0; i < weapons.Length; i++)
            {
                if (i >= WeaponIconSpaces.Count) return;

                if (weapons[i] == null)
                {
                    WeaponIconSpaces[i].sprite = EmptyIcon;
                    continue;
                }

                WeaponIconSpaces[i].sprite = weapons[i].m_Status.WeaponIcon;
            }
        }
    }
}
