using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;
using TMPro;
using Unity.STG.Game;

namespace Unity.STG.UI
{
    public class SoundControll : MonoBehaviour
    {
        [SerializeField] Sprite[] volumeSprites = new Sprite[2];

        private Button[] buttons = null;
        private TextMeshProUGUI[] texts = null;
        private Canvas canvas = null;
        private Image[] images = null;
        
        private bool m_IsChangeValue;
        private int m_PressCpunt = 0;
        private bool m_IsPressing = false;
        private const int StartChangeCount = 30;

        // Start is called before the first frame update
        void Start()
        {
            texts = GetComponentsInChildren<TextMeshProUGUI>();
            buttons = GetComponentsInChildren<Button>();
            canvas = GetComponent<Canvas>();
            images = GetComponentsInChildren<Image>();
        }

        // Update is called once per frame
        void Update()
        {
            if (!canvas.enabled) return;

            if (texts.Length!=0)
            {
                for(int i = 0; i < buttons.Length;i++)
                {
                    UpdateValue(i);
                    UpdateImage(i);

                    var rectTransform = buttons[i].GetComponent<RectTransform>();
                    // ボタンがアタッチされているゲームオブジェクトの範囲を取得
                    var localMousePosition = rectTransform.InverseTransformPoint(Input.mousePosition);

                    // ボタンの範囲内にマウスがあるかどうかを判定
                    if (!rectTransform.rect.Contains(localMousePosition)) continue;

                    if (Input.GetMouseButtonDown(0))
                    {
                        ChangeValue(i, -20);
                    }
                    else if (Input.GetMouseButtonDown(1))
                    {
                        ChangeValue(i,20);
                    }
                }
            }
        }

        void ChangeValue(int index,int value)
        {

            float volume = OnGetVolume(index) + value;

            OnSetVolume(index,Mathf.Clamp(volume, 0, 100));
        }

        void UpdateValue(int index)
        {
            texts[index*2 + 1].text = OnGetVolume(index).ToString();
        }

        void UpdateImage(int index)
        {
            int max = index * 5 + 4;//9
            int changeNum = 5;
            float value = OnGetVolume(index);
            if (value > 0.1f)
            {
                changeNum = 5 - (int)value / 20;//1
            }
            
            for (int i = max; i > max - 5; i--)
            {
                if (i > (max - changeNum))
                {
                    images[i + 1].sprite = volumeSprites[1];
                    continue;
                }

                images[i + 1].sprite = volumeSprites[0];
            }
        }

        float OnGetVolume(int index)
        {
            var audioM = AudioManager.Instance;

            if (0 > index || index >= audioM.GetVolumeTypeNum()) return 0;

            return audioM.GetVolume((AudioManager.AudioVolumeType)index);
        }

        void OnSetVolume(int index,float value)
        {
            var audioM = AudioManager.Instance;

            if (0 > index || index >= audioM.GetVolumeTypeNum()) return;

            audioM.SetVolume((AudioManager.AudioVolumeType)index,value);
        }
    }
}
