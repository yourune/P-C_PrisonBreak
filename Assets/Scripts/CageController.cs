using System.Collections;
using UnityEngine;

namespace SaveUs
{
    public class CageController : MonoBehaviour
    {
        [Header("케이지 설정")]
        public Transform cageDoor;
        public float doorOpenHeight   = 3f;
        public float doorOpenDuration = 1f;

        [Header("캐릭터 탈출")]
        public CharacterEscape characterEscape;   // 인스펙터에서 연결

        private bool    _isUnlocked = false;
        private Vector3 _doorStartPos;

        public bool IsUnlocked => _isUnlocked;

        void Start()
        {
            if (cageDoor != null)
                _doorStartPos = cageDoor.localPosition;
        }

        public void Unlock()
        {
            if (_isUnlocked) return;
            _isUnlocked = true;
            if (cageDoor != null)
                StartCoroutine(OpenDoor());
            GameManager.Instance?.OnCageUnlocked();
        }

        IEnumerator OpenDoor()
        {
            Vector3 targetPos = _doorStartPos + Vector3.up * doorOpenHeight;
            float elapsed = 0f;
            while (elapsed < doorOpenDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, elapsed / doorOpenDuration);
                cageDoor.localPosition = Vector3.Lerp(_doorStartPos, targetPos, t);
                yield return null;
            }
            cageDoor.localPosition = targetPos;

            // 문이 완전히 열린 뒤 캐릭터 탈출 시작
            characterEscape?.StartEscape();
        }
    }
}