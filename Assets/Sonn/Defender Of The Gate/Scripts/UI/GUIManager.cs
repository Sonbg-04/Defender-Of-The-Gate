using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Sonn.DefenderOfTheGate
{
    public class GUIManager : MonoBehaviour
    {
        public static GUIManager Ins;

        public GameObject homeGUI, gameGUI;
        public Dialog gameOverDialog;
        public TextMeshProUGUI mainCoinTxt, gamePlayCoinTxt;

        private void Awake()
        {
            Ins = this;
        }

        public void ShowGameGUI(bool isShow)
        {
            if (gameGUI)
            {
                gameGUI.SetActive(isShow);
            }
            if (homeGUI)
            {
                homeGUI.SetActive(!isShow);
            }
        }

        public void UpdateMainCoins()
        {
            if (mainCoinTxt)
            {
                mainCoinTxt.text = Pref.coins.ToString();
            }    
        }

        public void UpdateGamePlayCoins()
        {
            if (gamePlayCoinTxt)
            {
                gamePlayCoinTxt.text = Pref.coins.ToString();
            }
        }    
    }
}

