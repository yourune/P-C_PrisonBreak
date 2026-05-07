using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

namespace SaveUs
{
    public class SceneTransition : MonoBehaviour
    {
        public static SceneTransition Instance { get; private set; }
        public float fadeDuration = 0.5f;

        private bool _isFading = false;

        void Awake()
        {
            if (Instance != null) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        void OnEnable()  => SceneManager.sceneLoaded += OnSceneLoaded;
        void OnDisable() => SceneManager.sceneLoaded -= OnSceneLoaded;

        void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (!_isFading)
                StartCoroutine(FadeIn());
        }

        public void LoadScene(string sceneName)
        {
            if (_isFading) return;
            StartCoroutine(Transition(sceneName));
        }

        // ── 씬 진입 시 검정 → 투명 페이드인 ──
        IEnumerator FadeIn()
        {
            _isFading = true;
            GameObject overlay;
            var cg = CreateOverlay(out overlay);
            cg.alpha = 1f;
            yield return StartCoroutine(Fade(cg, 1f, 0f));
            Destroy(overlay);
            _isFading = false;
        }

        // ── 씬 전환: 투명 → 검정 → 로딩 → 검정 → 투명 ──
        IEnumerator Transition(string sceneName)
        {
            _isFading = true;

            GameObject overlay;
            var cg = CreateOverlay(out overlay);
            cg.alpha = 0f;

            // 페이드아웃 (현재씬 → 검정)
            yield return StartCoroutine(Fade(cg, 0f, 1f));

            // 비동기 로딩 (검정 화면 뒤에서)
            var op = SceneManager.LoadSceneAsync(sceneName);
            op.allowSceneActivation = false;
            while (op.progress < 0.9f)
                yield return null;
            yield return null;
            yield return null;
            op.allowSceneActivation = true;
            while (!op.isDone)
                yield return null;
            yield return null;
            yield return null;

            // 페이드인 (검정 → 새씬)
            yield return StartCoroutine(Fade(cg, 1f, 0f));

            Destroy(overlay);
            _isFading = false;
        }

        // ── NarrativeOverlay·EndingCanvas와 동일한 방식으로 Canvas 생성 ──
        CanvasGroup CreateOverlay(out GameObject root)
        {
            root = new GameObject("TransitionOverlay", typeof(RectTransform));
            DontDestroyOnLoad(root);

            var canvas = root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 9999;
            root.AddComponent<CanvasScaler>();

            var bgGO = new GameObject("BG", typeof(RectTransform));
            bgGO.transform.SetParent(root.transform, false);
            var bgRT = bgGO.GetComponent<RectTransform>();
            bgRT.anchorMin = Vector2.zero;
            bgRT.anchorMax = Vector2.one;
            bgRT.offsetMin = bgRT.offsetMax = Vector2.zero;
            bgGO.AddComponent<Image>().color = Color.black;

            var cg = root.AddComponent<CanvasGroup>();
            cg.interactable   = false;
            cg.blocksRaycasts = true;
            return cg;
        }

        IEnumerator Fade(CanvasGroup cg, float from, float to)
        {
            float elapsed = 0f;
            cg.alpha = from;
            while (elapsed < fadeDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                cg.alpha = Mathf.Lerp(from, to, elapsed / fadeDuration);
                yield return null;
            }
            cg.alpha = to;
        }
    }
}
