using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Sonn.DefenderOfTheGate
{
    public static class Pref
    {
        public static int bestScore
        {
            set
            {
                int oldBestScore = PlayerPrefs.GetInt(Const.BEST_SCORE_PREF, 0);
                if (oldBestScore < value)
                {
                    PlayerPrefs.SetInt(Const.BEST_SCORE_PREF, value);
                }    
            }
            get => PlayerPrefs.GetInt(Const.BEST_SCORE_PREF, 0);
        }

        public static int curPlayerId
        {
            set => PlayerPrefs.SetInt(Const.CUR_PLAYER_ID_PREF, value);
            get => PlayerPrefs.GetInt(Const.CUR_PLAYER_ID_PREF, 0);
        }

        public static int coins
        {
            set => PlayerPrefs.SetInt(Const.COIN_PREF, value);
            get => PlayerPrefs.GetInt(Const.COIN_PREF, 0);
        }

        public static float musicVolume
        {
            set => PlayerPrefs.SetFloat(Const.MUSIC_VOLUME, value);
            get => PlayerPrefs.GetFloat(Const.MUSIC_VOLUME, 0.5f);
        }

        public static float soundVolume
        {
            set => PlayerPrefs.SetFloat(Const.SOUND_VOLUME, value);
            get => PlayerPrefs.GetFloat(Const.SOUND_VOLUME, 0.5f);
        }

        public static void SetBool(string key, bool value)
        {
            if (value)
            {
                PlayerPrefs.SetInt(key, 1);
            }    
            else
            {
                PlayerPrefs.SetInt(key, 0);
            }
        }
        public static bool GetBool(string key)
        {
            int check = PlayerPrefs.GetInt(key);
            if (check == 0)
            {
                return false;
            }
            else if (check == 1)
            {
                return true;
            }
            return false;
        }
    }

}
