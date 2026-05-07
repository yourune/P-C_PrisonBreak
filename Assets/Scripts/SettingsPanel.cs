using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace SaveUs
{
    public class SettingsPanel : MonoBehaviour
    {
        [Header("패널 루트")]
        public GameObject panel;

        [Header("타이머")]
        public TextMeshProUGUI timerValueText;
        private int _minutes;

        [Header("비밀번호 입력")]
        public TMP_InputField kirbyPwField;
        public TMP_InputField pikachuPwField;

        [Header("볼륨")]
        public Slider volumeSlider;

        [Header("버튼")]
        public Button openButton;
        public Button closeButton;
        public Button saveButton;
        public Button exitButton;
        public Button minusBtn;
        public Button plusBtn;

        void Start()
        {
            _minutes = GameSettings.TimerMinutes;
            RefreshTimer();

            SetupPwField(kirbyPwField,   GameSettings.KirbyPassword);
            SetupPwField(pikachuPwField, GameSettings.PikachuPassword);

            if (volumeSlider != null)
            {
                volumeSlider.minValue = 0f;
                volumeSlider.maxValue = 1f;
                volumeSlider.value    = GameSettings.MasterVolume;
                volumeSlider.onValueChanged.AddListener(v => AudioListener.volume = v);
            }

            if (panel != null) panel.SetActive(false);

            openButton?.onClick.AddListener(Open);
            closeButton?.onClick.AddListener(Close);
            saveButton?.onClick.AddListener(Save);
            exitButton?.onClick.AddListener(() => Application.Quit());
            minusBtn?.onClick.AddListener(() => { _minutes = Mathf.Max(1,  _minutes - 1); RefreshTimer(); });
            plusBtn?.onClick.AddListener(()  => { _minutes = Mathf.Min(99, _minutes + 1); RefreshTimer(); });
        }

        void SetupPwField(TMP_InputField f, string initial)
        {
            if (f == null) return;
            f.contentType    = TMP_InputField.ContentType.Pin;
            f.characterLimit = 4;
            f.SetTextWithoutNotify(initial);
            f.ForceLabelUpdate();
        }

        void RefreshTimer()
        {
            if (timerValueText != null) timerValueText.text = _minutes.ToString();
        }

        void Open()  { if (panel != null) panel.SetActive(true); }
        void Close() { if (panel != null) panel.SetActive(false); }

        void Save()
        {
            GameSettings.TimerMinutes = _minutes;

            string kp = kirbyPwField?.text ?? "";
            string pp = pikachuPwField?.text ?? "";
            if (kp.Length == 4) GameSettings.KirbyPassword  = kp;
            if (pp.Length == 4) GameSettings.PikachuPassword = pp;

            GameSettings.MasterVolume  = volumeSlider?.value ?? 1f;
            AudioListener.volume       = GameSettings.MasterVolume;

            Close();
        }
    }
}
