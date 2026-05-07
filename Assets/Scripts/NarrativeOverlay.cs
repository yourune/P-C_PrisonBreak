using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace SaveUs
{
    public static class NarrativeOverlay
    {
        private static GameObject _active;
        private static Font       _korFont;

        public static void ForceClose()
        {
            if (_active != null) { Object.Destroy(_active); _active = null; }
        }

        public static IEnumerator Show(string text, float holdTime = 3f, float fadeTime = 1f)
        {
            ForceClose();

            var root = new GameObject("NarrativeOverlay");
            Object.DontDestroyOnLoad(root);
            _active = root;

            var canvas = root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10000;
            root.AddComponent<CanvasScaler>();
            root.AddComponent<GraphicRaycaster>();

            // 검정 배경
            var bgGO = new GameObject("BG", typeof(RectTransform));
            bgGO.transform.SetParent(root.transform, false);
            var bgRT = bgGO.GetComponent<RectTransform>();
            bgRT.anchorMin = Vector2.zero;
            bgRT.anchorMax = Vector2.one;
            bgRT.offsetMin = bgRT.offsetMax = Vector2.zero;
            bgGO.AddComponent<Image>().color = Color.black;

            // 흰 텍스트 (레거시 Text → OS 한글 폰트 직접 사용)
            var textGO = new GameObject("Text", typeof(RectTransform));
            textGO.transform.SetParent(root.transform, false);
            var textRT = textGO.GetComponent<RectTransform>();
            textRT.anchorMin = new Vector2(0.08f, 0.35f);
            textRT.anchorMax = new Vector2(0.92f, 0.65f);
            textRT.offsetMin = textRT.offsetMax = Vector2.zero;

            var txt = textGO.AddComponent<Text>();
            txt.text      = text;
            txt.fontSize  = 54;
            txt.fontStyle = FontStyle.Bold;
            txt.color     = Color.white;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.horizontalOverflow = HorizontalWrapMode.Wrap;
            txt.verticalOverflow   = VerticalWrapMode.Overflow;
            txt.lineSpacing        = 1.3f;

            // 맑은 고딕 Bold (Resources 번들) — 최초 1회만 로드
            if (_korFont == null)
                _korFont = Resources.Load<Font>("Fonts/MalgunGothicBold");
            if (_korFont != null) txt.font = _korFont;

            // CanvasGroup 페이드
            var cg = root.AddComponent<CanvasGroup>();
            cg.alpha = 0f;
            cg.interactable   = false;
            cg.blocksRaycasts = false;

            for (float e = 0f; e < fadeTime; e += Time.unscaledDeltaTime)
            {
                if (root == null) yield break;
                cg.alpha = Mathf.Clamp01(e / fadeTime);
                yield return null;
            }
            if (root == null) yield break;
            cg.alpha = 1f;

            yield return new WaitForSecondsRealtime(holdTime);
            if (root == null) yield break;

            for (float e = 0f; e < fadeTime; e += Time.unscaledDeltaTime)
            {
                if (root == null) yield break;
                cg.alpha = Mathf.Clamp01(1f - e / fadeTime);
                yield return null;
            }

            if (root != null) { Object.Destroy(root); _active = null; }
            yield return null;
        }
    }
}
