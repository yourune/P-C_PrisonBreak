using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using UnityEngine.SceneManagement;
using TMPro;

namespace SaveUs
{
    public class IntroAnimation : MonoBehaviour
    {
        [Header("UI 참조")]
        public CanvasGroup fadeOverlay;
        public TextMeshProUGUI titleText;
        public TextMeshProUGUI subtitleText;
        public TextMeshProUGUI captionText;
        public Button skipButton;

        [Header("영상 재생")]
        public RawImage videoDisplay;
        public float totalDuration = 10f;

        private bool _skipped = false;
        private VideoPlayer _vp;
        private RenderTexture _rt;

        void Start()
        {
            BgmManager.Instance?.FadeOutAndStop();

            if (skipButton != null)
                skipButton.onClick.AddListener(OnSkip);

            var videoPath = System.IO.Path.Combine(Application.streamingAssetsPath, "Video/Intro.mp4");
            if (System.IO.File.Exists(videoPath))
                StartCoroutine(PlayVideo(videoPath));
            else
                StartCoroutine(PlayDummyIntro());
        }

        void OnSkip()
        {
            if (_skipped) return;
            _skipped = true;
            NarrativeOverlay.ForceClose();
            StopVideoPlayer();
            StopAllCoroutines();
            StartCoroutine(BlackoutAndLoad());
        }

        void StopVideoPlayer()
        {
            if (_vp == null) return;
            _vp.Stop();
            _vp.url = "";
        }

        IEnumerator PlayVideo(string videoPath)
        {
            _rt = new RenderTexture(1920, 1080, 0);

            // DontDestroyOnLoad 씬의 캔버스(SceneTransition 등)를 피하고
            // 현재 활성 씬의 캔버스만 사용
            Canvas canvas = null;
            foreach (var c in FindObjectsOfType<Canvas>())
            {
                if (c.gameObject.scene ==
                    UnityEngine.SceneManagement.SceneManager.GetActiveScene())
                { canvas = c; break; }
            }
            if (canvas == null) yield break;

            var rawGO = new GameObject("VideoDisplay", typeof(RectTransform));
            rawGO.transform.SetParent(canvas.transform, false);
            rawGO.transform.SetSiblingIndex(1);
            _vp = rawGO.AddComponent<VideoPlayer>();
            var rawImg = rawGO.AddComponent<RawImage>();
            rawImg.color = Color.white;
            var rawRect = rawGO.GetComponent<RectTransform>();
            rawRect.anchorMin = Vector2.zero;
            rawRect.anchorMax = Vector2.one;
            rawRect.offsetMin = rawRect.offsetMax = Vector2.zero;
            rawImg.texture = _rt;

            _vp.url = "file://" + videoPath;
            _vp.renderMode = VideoRenderMode.RenderTexture;
            _vp.targetTexture = _rt;
            _vp.isLooping = false;
            _vp.playOnAwake = false;
            _vp.audioOutputMode = VideoAudioOutputMode.Direct;

            _vp.Prepare();
            float waitTime = 0f;
            while (!_vp.isPrepared && waitTime < 5f)
            {
                waitTime += Time.deltaTime;
                yield return null;
            }
            _vp.Stop(); // Prepare 후 자동재생 방지

            // ── 인트로 시작 내레이션 (fadeOverlay 검정 상태 유지) ──
            yield return StartCoroutine(NarrativeOverlay.Show("평화로운 오후,\n피카츄와 커비는 즐겁게 놀고 있는데...."));
            if (_skipped) yield break;

            // 이벤트 먼저 연결, 영상 시작 → 2프레임 버퍼링 → fadeOverlay 페이드아웃
            bool finished = false;
            _vp.loopPointReached += delegate { finished = true; };
            _vp.Play();
            yield return null;
            yield return null;
            yield return Fade(fadeOverlay, 1f, 0f, 0.5f); // 영상 보이기 시작

            while (!finished && !_skipped)
                yield return null;

            if (!_skipped)
            {
                StopVideoPlayer();
                // 마지막 프레임 숨기기: fadeOverlay를 먼저 검정으로
                yield return Fade(fadeOverlay, 0f, 1f, 0.3f);
                // ── 인트로 끝 내레이션 ──
                yield return StartCoroutine(NarrativeOverlay.Show("이게 어쩜 일이람,\n쿠파가 둘을 납치해갔다!!!"));
                if (_skipped) yield break;
                yield return BlackoutAndLoad();
            }
        }

        IEnumerator PlayDummyIntro()
        {
            SetAlpha(titleText, 0f);
            SetAlpha(subtitleText, 0f);
            SetAlpha(captionText, 0f);

            yield return Fade(fadeOverlay, 1f, 0f, 1f);

            if (titleText != null)
            {
                titleText.transform.localScale = Vector3.zero;
                yield return FadeAndScale(titleText, 0f, 1f, 1f);
            }
            yield return new WaitForSeconds(0.5f);
            yield return Fade(subtitleText, 0f, 1f, 1f);
            yield return new WaitForSeconds(1f);

            if (captionText != null)
            {
                captionText.text = "";
                string full = "Find the password and rescue them!";
                SetAlpha(captionText, 1f);
                foreach (char c in full)
                {
                    if (_skipped) yield break;
                    captionText.text += c;
                    yield return new WaitForSeconds(0.06f);
                }
            }
            yield return new WaitForSeconds(2f);

            if (!_skipped)
                yield return BlackoutAndLoad();
        }

        IEnumerator BlackoutAndLoad()
        {
            if (fadeOverlay != null)
            {
                fadeOverlay.blocksRaycasts = true;
                yield return Fade(fadeOverlay, fadeOverlay.alpha, 1f, 0.3f);
            }
            yield return null;

            if (SceneTransition.Instance != null)
                SceneTransition.Instance.LoadScene(GameConfig.MainSceneName);
            else
                SceneManager.LoadScene(GameConfig.MainSceneName);
        }

        IEnumerator Fade(CanvasGroup cg, float from, float to, float dur)
        {
            if (cg == null) { yield return new WaitForSeconds(dur); yield break; }
            float t = 0f;
            while (t < dur)
            {
                if (_skipped && to < from) yield break;
                t += Time.deltaTime;
                cg.alpha = Mathf.Lerp(from, to, t / dur);
                yield return null;
            }
            cg.alpha = to;
        }

        IEnumerator Fade(TextMeshProUGUI tmp, float from, float to, float dur)
        {
            if (tmp == null) { yield return new WaitForSeconds(dur); yield break; }
            float t = 0f; var c = tmp.color;
            while (t < dur) { if (_skipped) yield break; t += Time.deltaTime; c.a = Mathf.Lerp(from, to, t / dur); tmp.color = c; yield return null; }
            c.a = to; tmp.color = c;
        }

        IEnumerator FadeAndScale(TextMeshProUGUI tmp, float fromA, float toA, float dur)
        {
            if (tmp == null) { yield return new WaitForSeconds(dur); yield break; }
            float t = 0f; var c = tmp.color;
            while (t < dur) { if (_skipped) yield break; t += Time.deltaTime; float p = Mathf.SmoothStep(0f, 1f, t / dur); c.a = Mathf.Lerp(fromA, toA, p); tmp.color = c; tmp.transform.localScale = Vector3.one * Mathf.Lerp(0.5f, 1f, p); yield return null; }
            c.a = toA; tmp.color = c; tmp.transform.localScale = Vector3.one;
        }

        void SetAlpha(TextMeshProUGUI tmp, float a) { if (tmp == null) return; var c = tmp.color; c.a = a; tmp.color = c; }

        void OnDestroy()
        {
            if (_rt != null) { _rt.Release(); _rt = null; }
        }
    }
}