using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SaveUs
{
    public class ClickEffect : MonoBehaviour
    {
        [Header("사운드")]
        public AudioClip clickSound;

        [Header("VFX")]
        public GameObject vfxPrefab;
        public float vfxDepth    = 4.5f;
        public float vfxLifetime = 1.2f;
        public float vfxScale    = 0.35f;

        private AudioSource _audio;
        private Camera      _camLeft;
        private Camera      _camRight;
        private Transform   _cameraParent;

        void Start()
        {
            _audio = gameObject.AddComponent<AudioSource>();
            _audio.playOnAwake  = false;
            _audio.spatialBlend = 0f;

            var cl = GameObject.Find("CameraLeft");
            var cr = GameObject.Find("CameraRight");
            if (cl != null) _camLeft  = cl.GetComponent<Camera>();
            if (cr != null) _camRight = cr.GetComponent<Camera>();

            if (cl != null && cl.transform.parent != null)
                _cameraParent = cl.transform.parent;
        }

        void Update()
        {
            var mouse = Mouse.current;
            if (mouse == null || !mouse.leftButton.wasPressedThisFrame) return;

            Vector2 screenPos = mouse.position.ReadValue();

            if (_audio != null && clickSound != null)
                _audio.PlayOneShot(clickSound, 0.5f);

            // UI 버튼 위 클릭 시 VFX·흔들기 스킵
            var es = UnityEngine.EventSystems.EventSystem.current;
            if (es != null && es.IsPointerOverGameObject()) return;

            SpawnVFX(screenPos);
            StartCoroutine(ShakeParent());
        }

        void SpawnVFX(Vector2 screenPos)
        {
            if (vfxPrefab == null) return;
            Camera cam = screenPos.x < Screen.width * 0.5f ? _camLeft : _camRight;
            if (cam == null) return;
            Ray ray = cam.ScreenPointToRay(new Vector3(screenPos.x, screenPos.y, 0f));
            var vfx = Instantiate(vfxPrefab, ray.GetPoint(vfxDepth), Quaternion.identity);
            vfx.transform.localScale = Vector3.one * vfxScale;
            Destroy(vfx, vfxLifetime);
        }

        IEnumerator ShakeParent()
        {
            if (_cameraParent == null) yield break;
            Vector3 origin  = _cameraParent.localPosition;
            float elapsed   = 0f;
            float duration  = 0.3f;
            float magnitude = 0.04f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = 1f - elapsed / duration;
                _cameraParent.localPosition = origin + (Vector3)(Random.insideUnitCircle * magnitude * t);
                yield return null;
            }
            _cameraParent.localPosition = origin;
        }
    }
}