using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.STG.Weapon;

namespace Unity.STG.Player
{

    public class WeaponIndicator : MonoBehaviour
    {
        [System.Serializable]
        public struct IndicatorVisual
        {
            public string text;
            public Color fillImageColor;
        }

        [System.Serializable]
        public struct WeaponIndicatorInfo
        {
            public TextMeshProUGUI textComp;
            public Image fillImage;
            public WeaponController controller { get; set; }
            //{0:通常,1:チャージ武器}
            public List<IndicatorVisual> indicatorVisual;
        }

        public List<WeaponIndicatorInfo> Indicators;

        private bool isActive;

        private float[] m_IndicatorMaxFillAmount;

        private void Start()
        {
            int length = Indicators.Count;
            m_IndicatorMaxFillAmount = new float[length];

            //それぞれのFillの最大値を保存する。
            for (int i = 0; i < length; i++)
            {
                m_IndicatorMaxFillAmount[i] = Indicators[i].fillImage.fillAmount;
                SetActiveIndcator(i,false);
            }
        }

        public void SetWeaponIndicator(int index, WeaponController controller)
        {
            if (Indicators.Count <= index||Indicators[index].fillImage == null) return;

            //代入のために一旦別の変数に保存
            var indicatorInfo = Indicators[index];
            indicatorInfo.controller = controller;
            indicatorInfo.fillImage.enabled = controller ? true : false;
            indicatorInfo.textComp.enabled = controller ? true : false;
            Indicators[index] = indicatorInfo;
        }

        // Update is called once per frame
        void Update()
        {
            UpdateIndicator();
        }

        void UpdateIndicator()
        {
            for (int i = 0; i < Indicators.Count; i++)
            {
                if (Indicators[i].controller)
                {
                    float coolTime = Indicators[i].controller.CalcNextShotCoolTime();

                    if (coolTime <= 0.0f)
                    {
                        //チャージ武器の場合
                        if (Indicators[i].controller.m_Status.ShootType == WeaponShootType.Charge)
                        {
                            if (Indicators[i].controller.CurrentCharge > 0.1f)
                            {

                                SetActiveIndcator(i,true);
                                SetIndicatorInfo(i,1, Indicators[i].controller.CurrentCharge);
                                continue;
                            }
                        }

                        SetActiveIndcator(i, false);
                        continue;
                    }

                    SetActiveIndcator(i, true);
                    SetIndicatorInfo(i, 0, coolTime);
                }
            }
        }

        void SetActiveIndcator(int index,bool isActive)
        {
            Indicators[index].fillImage.enabled = isActive;
            Indicators[index].textComp.enabled = isActive;
        }

        void SetIndicatorInfo(int index,int valueType,float value)
        {
            Indicators[index].textComp.text = Indicators[index].indicatorVisual[valueType].text;
            Indicators[index].fillImage.color = Indicators[index].indicatorVisual[valueType].fillImageColor;
            Indicators[index].fillImage.fillAmount = value * m_IndicatorMaxFillAmount[index];
        }
    }
}

