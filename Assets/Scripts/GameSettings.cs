using UnityEngine;

namespace SaveUs
{
    public static class GameSettings
    {
        public static int TimerMinutes
        {
            get => PlayerPrefs.GetInt("gs_timer", 20);
            set { PlayerPrefs.SetInt("gs_timer", value); PlayerPrefs.Save(); }
        }

        public static string KirbyPassword
        {
            get => PlayerPrefs.GetString("gs_kirby_pw", "1234");
            set { PlayerPrefs.SetString("gs_kirby_pw", value); PlayerPrefs.Save(); }
        }

        public static string PikachuPassword
        {
            get => PlayerPrefs.GetString("gs_pikachu_pw", "5678");
            set { PlayerPrefs.SetString("gs_pikachu_pw", value); PlayerPrefs.Save(); }
        }

        public static float MasterVolume
        {
            get => PlayerPrefs.GetFloat("gs_volume", 1f);
            set { PlayerPrefs.SetFloat("gs_volume", Mathf.Clamp01(value)); PlayerPrefs.Save(); }
        }
    }
}
