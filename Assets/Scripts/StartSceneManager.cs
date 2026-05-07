using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

namespace SaveUs
{
    public class StartSceneManager : MonoBehaviour
    {
        public CanvasGroup fadeOverlay;
        public Button startButton;

        void Start()
        {
            // 자체 fadeOverlay 숨김 (SceneTransition이 담당)
            if (fadeOverlay != null) fadeOverlay.alpha = 0f;

            if (startButton != null)
                startButton.onClick.AddListener(OnStartClicked);
        }

        void OnStartClicked()
        {
            startButton.interactable = false;
            if (SceneTransition.Instance != null)
                SceneTransition.Instance.LoadScene(GameConfig.IntroSceneName);
            else
                SceneManager.LoadScene(GameConfig.IntroSceneName);
        }
    }
}