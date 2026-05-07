using UnityEngine;

namespace SaveUs
{
    public class PikachuIdle : MonoBehaviour
    {
        [Header("Idle 파라미터")]
        public float bodySwaySpeed  = 0.65f;
        public float bodySwayAmount = 1.8f;
        public float headBobSpeed   = 0.85f;
        public float headBobAmount  = 2.5f;
        public float breathSpeed    = 1.1f;
        public float breathAmount   = 0.8f;

        private Transform _spine1, _spine2, _head;
        private Transform _lShoulder, _rShoulder;
        private Transform _lArm,      _rArm;
        private Transform _lForeArm,  _rForeArm;

        private Quaternion _baseSpine1, _baseSpine2, _baseHead;

        void Start()
        {
            var smr = GetComponentInChildren<SkinnedMeshRenderer>();
            if (smr == null) return;

            foreach (var bone in smr.bones)
            {
                if (bone == null) continue;
                switch (bone.name)
                {
                    case "Spine1":    _spine1    = bone; break;
                    case "Spine2":    _spine2    = bone; break;
                    case "Head":      _head      = bone; break;
                    case "LShoulder": _lShoulder = bone; break;
                    case "RShoulder": _rShoulder = bone; break;
                    case "LArm":      _lArm      = bone; break;
                    case "RArm":      _rArm      = bone; break;
                    case "LForeArm":  _lForeArm  = bone; break;
                    case "RForeArm":  _rForeArm  = bone; break;
                }
            }

            ApplyArmPose();

            if (_spine1 != null) _baseSpine1 = _spine1.localRotation;
            if (_spine2 != null) _baseSpine2 = _spine2.localRotation;
            if (_head   != null) _baseHead   = _head.localRotation;
        }

        void ApplyArmPose()
        {
            // 바인드포즈 X: RShoulder=+46, LShoulder=-46 (부호 반대)
            // 같은 방향으로 팔을 올리려면 LShoulder는 +50, RShoulder는 -50

            // 오른팔 (로컬 X=-46 → -50적용 → -4: 앞으로)
            if (_rShoulder != null) _rShoulder.localRotation *= Quaternion.Euler(-50f, 0f,  15f);
            if (_rArm      != null) _rArm.localRotation      *= Quaternion.Euler( 20f, 0f,   0f);
            if (_rForeArm  != null) _rForeArm.localRotation  *= Quaternion.Euler(  0f, 0f, -15f);

            // 왼팔 (로컬 X=+46 → +50적용 → -4와 대칭: 앞으로)
            // X부호 반전, Z도 반전
            if (_lShoulder != null) _lShoulder.localRotation *= Quaternion.Euler( 50f, 0f, -15f);
            if (_lArm      != null) _lArm.localRotation      *= Quaternion.Euler(-20f, 0f,   0f);
            if (_lForeArm  != null) _lForeArm.localRotation  *= Quaternion.Euler(  0f, 0f,  15f);
        }

        void LateUpdate()
        {
            float t = Time.time;

            float breath = Mathf.Sin(t * breathSpeed) * breathAmount;

            if (_spine1 != null)
                _spine1.localRotation = _baseSpine1 * Quaternion.Euler(breath * 0.5f, 0f, 0f);

            if (_spine2 != null)
                _spine2.localRotation = _baseSpine2 * Quaternion.Euler(
                    breath + Mathf.Sin(t * bodySwaySpeed)        * bodySwayAmount,
                    Mathf.Sin(t * bodySwaySpeed * 0.6f)          * 1.2f,
                    Mathf.Sin(t * bodySwaySpeed * 0.8f)          * 1.0f
                );

            if (_head != null)
                _head.localRotation = _baseHead * Quaternion.Euler(
                    Mathf.Sin(t * headBobSpeed)          * headBobAmount,
                    Mathf.Sin(t * headBobSpeed * 0.7f)   * (headBobAmount * 1.2f),
                    Mathf.Sin(t * headBobSpeed * 0.5f)   * 1.0f
                );
        }
    }
}