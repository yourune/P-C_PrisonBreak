using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace SaveUs
{
    public class PasswordInput : MonoBehaviour
    {
        [Header("정답 설정")]
        public string correctPassword = "1234";

        [Header("UI 컴포넌트")]
        public TextMeshProUGUI[] digitTexts = new TextMeshProUGUI[4]; // 자리별 텍스트 박스
        public Image[] digitBoxImages = new Image[4];                  // 자리별 박스 배경
        public Image borderImage;
        public CageController cageController;

        [Header("사운드")]
        public AudioClip numberClickSfx;  // 숫자 패드 클릭
        public AudioClip buttonClickSfx;  // OK / ← 버튼 클릭
        public AudioClip correctSfx;      // 정답 성공 징글
        public AudioClip wrongSfx;        // 오답 소리
        private AudioSource _audio;

        [Header("색상")]
        public Color normalColor = Color.white;
        public Color errorColor = Color.red;
        public Color filledColor = new Color(0.2f, 0.2f, 0.35f, 1f);  // 숫자 채워진 박스 색
        public Color emptyColor  = new Color(0.1f, 0.1f, 0.18f, 0.9f); // 빈 박스 색

        private string _inputBuffer = "";
        private bool _isProcessing = false;

        void Start()
        {
            // GameSettings에서 비밀번호 로드 (Inspector 값 덮어쓰기)
            if (gameObject.name.Contains("Kirby"))
                correctPassword = GameSettings.KirbyPassword;
            else if (gameObject.name.Contains("Pikachu"))
                correctPassword = GameSettings.PikachuPassword;

            Debug.Log("[PasswordInput] Start - " + gameObject.name);
            _audio = gameObject.AddComponent<AudioSource>();
            _audio.playOnAwake = false;
            _audio.spatialBlend = 0f;
            RefreshDisplay();
            ConnectButtons();
        }

        void ConnectButtons()
        {
            var buttons = GetComponentsInChildren<Button>(true);
            int connected = 0;
            foreach (var btn in buttons)
            {
                btn.onClick.RemoveAllListeners();
                string btnName = btn.gameObject.name;
                if (btnName == "Btn_←")
                {
                    btn.onClick.AddListener(OnBackspace);
                    connected++;
                }
                else if (btnName == "Btn_OK")
                {
                    btn.onClick.AddListener(OnConfirm);
                    connected++;
                }
                else if (btnName.StartsWith("Btn_"))
                {
                    string digit = btnName.Substring(4);
                    if (digit.Length == 1 && digit[0] >= '0' && digit[0] <= '9')
                    {
                        string captured = digit;
                        btn.onClick.AddListener(() => OnNumberPressed(captured));
                        connected++;
                    }
                }
            }
            Debug.Log("[PasswordInput] " + connected + "개 버튼 연결 - " + gameObject.name);
        }

        public void OnNumberPressed(string digit)
        {
            if (_isProcessing) return;
            if (_inputBuffer.Length >= GameConfig.PasswordLength) return;
            _inputBuffer += digit;
            Debug.Log("[PasswordInput] 입력: " + _inputBuffer);
            if (_audio != null && numberClickSfx != null) _audio.PlayOneShot(numberClickSfx, 0.8f);
            RefreshDisplay();
            if (_inputBuffer.Length == GameConfig.PasswordLength)
                StartCoroutine(AutoCheck());
        }

        public void OnBackspace()
        {
            if (_isProcessing) return;
            if (_inputBuffer.Length == 0) return;
            _inputBuffer = _inputBuffer.Substring(0, _inputBuffer.Length - 1);
            if (_audio != null && buttonClickSfx != null) _audio.PlayOneShot(buttonClickSfx, 0.8f);
            RefreshDisplay();
        }

        public void OnConfirm()
        {
            if (_isProcessing) return;
            if (_inputBuffer.Length == 0) return;
            if (_audio != null && buttonClickSfx != null) _audio.PlayOneShot(buttonClickSfx, 1.0f);
            StartCoroutine(AutoCheck());
        }

        IEnumerator AutoCheck()
        {
            _isProcessing = true;
            yield return new WaitForSeconds(0.25f);
            if (_inputBuffer == correctPassword)
            {
                Debug.Log("[PasswordInput] 정답!");
                if (_audio != null && correctSfx != null) _audio.PlayOneShot(correctSfx, 1.0f);
                SetBorderColor(Color.green);
                yield return new WaitForSeconds(0.3f);
                cageController?.Unlock();
            }
            else
            {
                Debug.Log("[PasswordInput] 오답: " + _inputBuffer);
                yield return ShakeAndReset();
            }
            _isProcessing = false;
        }

        void RefreshDisplay()
        {
            for (int i = 0; i < GameConfig.PasswordLength; i++)
            {
                bool filled = i < _inputBuffer.Length;

                // 텍스트
                if (i < digitTexts.Length && digitTexts[i] != null)
                    digitTexts[i].text = filled ? _inputBuffer[i].ToString() : "";

                // 박스 배경색
                if (i < digitBoxImages.Length && digitBoxImages[i] != null)
                    digitBoxImages[i].color = filled ? filledColor : emptyColor;
            }
        }

        void SetBorderColor(Color color)
        {
            if (borderImage != null) borderImage.color = color;
        }

        IEnumerator ShakeAndReset()
        {
            if (_audio != null && wrongSfx != null) _audio.PlayOneShot(wrongSfx, 1.0f);
            SetBorderColor(errorColor);
            Vector3 origin = transform.localPosition;
            float duration = 0.35f;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float x = Mathf.Sin(elapsed * 55f) * 10f * (1f - elapsed / duration);
                transform.localPosition = origin + new Vector3(x, 0f, 0f);
                yield return null;
            }
            transform.localPosition = origin;
            yield return new WaitForSeconds(0.2f);
            _inputBuffer = "";
            RefreshDisplay();
            SetBorderColor(normalColor);
        }
    }
}