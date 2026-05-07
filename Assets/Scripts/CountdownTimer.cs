using UnityEngine;
using TMPro;

namespace SaveUs
{
    public class CountdownTimer : MonoBehaviour
    {
        public TextMeshProUGUI timerText;

        private float _remaining;
        private bool  _active;

        void Start()
        {
            _remaining = GameSettings.TimerMinutes * 60f;
            _active    = _remaining > 0f;
            Debug.Log($"[GameSettings] 커비PW={GameSettings.KirbyPassword}  " +
                      $"피카츄PW={GameSettings.PikachuPassword}  " +
                      $"타이머={GameSettings.TimerMinutes}분");
            Refresh();
        }

        void Update()
        {
            if (!_active) return;
            _remaining -= Time.deltaTime;
            if (_remaining <= 0f) { _remaining = 0f; _active = false; }
            Refresh();
        }

        void Refresh()
        {
            if (timerText == null) return;
            int t = Mathf.CeilToInt(_remaining);
            timerText.text = $"{t / 60:00}:{t % 60:00}";
        }
    }
}
