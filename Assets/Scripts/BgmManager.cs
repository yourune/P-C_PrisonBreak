using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SaveUs
{
    public class BgmManager : MonoBehaviour
    {
        public static BgmManager Instance { get; private set; }

        [Header("BGM")]
        public AudioClip startBgm;
        public AudioClip mainBgm;
        [Range(0f, 1f)] public float volume = 0.6f;
        public float crossfadeDuration = 1.5f;

        private AudioSource _source;

        void Awake()
        {
            if (Instance != null) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            // 이 오브젝트가 AudioListener를 담당
            gameObject.AddComponent<AudioListener>();

            _source = gameObject.AddComponent<AudioSource>();
            _source.loop = true;
            _source.playOnAwake = false;
            _source.volume = volume;
        }

        void Start()
        {
            // 저장된 볼륨 적용
            AudioListener.volume = GameSettings.MasterVolume;

            // sceneLoaded는 이미 지나갔으므로 현재 씬 BGM을 직접 트리거
            DisableDuplicateListeners();
            OnSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
        }

        void OnEnable()  => SceneManager.sceneLoaded += OnSceneLoaded;
        void OnDisable() => SceneManager.sceneLoaded -= OnSceneLoaded;

        void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            DisableDuplicateListeners();

            if (scene.name == GameConfig.StartSceneName && startBgm != null)
                SwitchTo(startBgm);
            else if (scene.name == GameConfig.MainSceneName && mainBgm != null)
                SwitchTo(mainBgm);
            else if (scene.name == GameConfig.IntroSceneName)
                FadeOutAndStop();
        }

        public void FadeOutAndStop(float duration = 1.0f)
        {
            StopAllCoroutines();
            StartCoroutine(FadeOutCoroutine(duration));
        }

        IEnumerator FadeOutCoroutine(float duration)
        {
            float startVol = _source.volume;
            for (float e = 0f; e < duration; e += Time.unscaledDeltaTime)
            {
                _source.volume = Mathf.Lerp(startVol, 0f, e / duration);
                yield return null;
            }
            _source.Stop();
            _source.volume = volume;
        }

        void DisableDuplicateListeners()
        {
            foreach (var al in FindObjectsOfType<AudioListener>())
                if (al.gameObject != gameObject) al.enabled = false;
        }

        void SwitchTo(AudioClip clip)
        {
            if (_source.clip == clip && _source.isPlaying) return;
            StopAllCoroutines();
            StartCoroutine(CrossFade(clip));
        }

        IEnumerator CrossFade(AudioClip next)
        {
            float half = crossfadeDuration * 0.5f;

            if (_source.isPlaying)
            {
                float startVol = _source.volume;
                for (float e = 0f; e < half; e += Time.unscaledDeltaTime)
                {
                    _source.volume = Mathf.Lerp(startVol, 0f, e / half);
                    yield return null;
                }
                _source.Stop();
            }

            _source.clip = next;
            _source.volume = 0f;
            _source.Play();

            for (float e = 0f; e < half; e += Time.unscaledDeltaTime)
            {
                _source.volume = Mathf.Lerp(0f, volume, e / half);
                yield return null;
            }
            _source.volume = volume;
        }
    }
}
