using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using TMPro;

namespace SaveUs
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("케이지")]
        public CageController kirbyCage;
        public CageController pikachuCage;

        [Header("클리어 UI")]
        public GameObject clearPanel;
        public TextMeshProUGUI clearText;
        public ParticleSystem clearParticle;

        private int _unlockedCount = 0;
        private bool _endingPlaying = false;

        void Awake() { Instance = this; }

        void Start()
        {
            if (clearPanel != null)
                clearPanel.SetActive(false);

            if (clearPanel != null)
            {
                var btn = clearPanel.transform.Find("EndingButton");
                if (btn != null)
                    btn.GetComponent<Button>()?.onClick.AddListener(OnEndingButtonClicked);
            }
        }

        public void OnCageUnlocked()
        {
            _unlockedCount++;
            if (_unlockedCount >= 2)
                StartCoroutine(ShowClear());
        }

        IEnumerator ShowClear()
        {
            yield return new WaitForSeconds(0.8f);
            if (clearPanel != null) clearPanel.SetActive(true);
            if (clearParticle != null) clearParticle.Play();
            if (clearText != null)
            {
                clearText.transform.localScale = Vector3.zero;
                float t = 0f;
                while (t < 1f)
                {
                    t += Time.deltaTime * 3f;
                    clearText.transform.localScale = Vector3.one * Mathf.SmoothStep(0f, 1f, t);
                    yield return null;
                }
            }
        }

        void OnEndingButtonClicked()
        {
            if (_endingPlaying) return;
            _endingPlaying = true;
            StartCoroutine(PlayEndingVideo());
        }

        IEnumerator PlayEndingVideo()
        {
            // 아웃트로 BGM 페이드아웃
            BgmManager.Instance?.FadeOutAndStop();

            string videoPath = System.IO.Path.Combine(Application.streamingAssetsPath,
                "Video/" + GameConfig.EndingVideoFileName);

            // ── 오버레이 캔버스 생성 ──
            var canvasGO = new GameObject("EndingCanvas");
            DontDestroyOnLoad(canvasGO);
            var canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 9998;
            canvasGO.AddComponent<CanvasScaler>();
            canvasGO.AddComponent<GraphicRaycaster>();

            var bgGO = new GameObject("BG");
            bgGO.transform.SetParent(canvasGO.transform, false);
            var bgImg = bgGO.AddComponent<Image>();
            bgImg.color = Color.black;
            var bgRect = bgGO.GetComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.offsetMin = bgRect.offsetMax = Vector2.zero;

            var cg = canvasGO.AddComponent<CanvasGroup>();
            cg.alpha = 0f;
            cg.blocksRaycasts = true;

            yield return FadeGroup(cg, 0f, 1f, 0.4f);

            if (System.IO.File.Exists(videoPath))
            {
                var rt = new RenderTexture(1920, 1080, 0);

                var rawGO = new GameObject("Video");
                rawGO.transform.SetParent(canvasGO.transform, false);
                var rawImg = rawGO.AddComponent<RawImage>();
                rawImg.texture = rt;
                var rawRect = rawGO.GetComponent<RectTransform>();
                rawRect.anchorMin = Vector2.zero;
                rawRect.anchorMax = Vector2.one;
                rawRect.offsetMin = rawRect.offsetMax = Vector2.zero;

                var vp = rawGO.AddComponent<VideoPlayer>();
                vp.url = "file://" + videoPath;
                vp.renderMode = VideoRenderMode.RenderTexture;
                vp.targetTexture = rt;
                vp.isLooping = false;
                vp.playOnAwake = false;
                vp.audioOutputMode = VideoAudioOutputMode.Direct;

                vp.Prepare();
                float waitPrepare = 0f;
                while (!vp.isPrepared && waitPrepare < 5f)
                {
                    waitPrepare += Time.deltaTime;
                    yield return null;
                }
                vp.Stop(); // Prepare 후 자동재생 방지

                // 아웃트로 시작 내레이션
                yield return StartCoroutine(NarrativeOverlay.Show("친구들의 도움으로 피카츄와 커비는\n무사히 탈출하게된다.\n고마워 모두들!!!"));

                vp.Play();

                bool done = false;
                vp.loopPointReached += delegate { done = true; };

                // ── Phase 1: 4초 동안 정상 속도(1.0x) ──
                float t1 = 0f;
                while (t1 < 4f && !done)
                {
                    t1 += Time.deltaTime;
                    yield return null;
                }

                // ── Phase 2: 8초에 걸쳐 1.0x → 0.05x 로 서서히 감속 ──
                float t2 = 0f;
                float slowDuration = 8f;
                while (!done)
                {
                    t2 += Time.deltaTime;
                    float progress = Mathf.Clamp01(t2 / slowDuration);
                    vp.playbackSpeed = Mathf.Lerp(1f, 0.05f, Mathf.SmoothStep(0f, 1f, progress));
                    yield return null;
                }

                vp.playbackSpeed = 1f;
                vp.Stop();
                rt.Release();
            }
            else
            {
                yield return new WaitForSeconds(12f);
            }

            // ── 페이드아웃 → 검정 유지 → StartScene ──
            yield return FadeGroup(cg, 1f, 0f, 0.5f);
            yield return new WaitForSeconds(0.2f);
            yield return FadeGroup(cg, 0f, 1f, 0.4f);

            Object.Destroy(canvasGO);

            if (SceneTransition.Instance != null)
                SceneTransition.Instance.LoadScene(GameConfig.StartSceneName);
            else
                UnityEngine.SceneManagement.SceneManager.LoadScene(GameConfig.StartSceneName);
        }

        IEnumerator FadeGroup(CanvasGroup cg, float from, float to, float dur)
        {
            float elapsed = 0f;
            cg.alpha = from;
            while (elapsed < dur)
            {
                elapsed += Time.deltaTime;
                cg.alpha = Mathf.Lerp(from, to, elapsed / dur);
                yield return null;
            }
            cg.alpha = to;
        }
    }
}