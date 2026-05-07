using UnityEngine;

namespace SaveUs
{
    /// <summary>
    /// 커비 Idle 애니메이션
    /// - Root_Bone(몸통)을 흔들며 호흡감 표현
    /// - Bone_LFoot / Bone_RFoot 는 월드 위치를 매 프레임 고정
    /// </summary>
    public class KirbyIdle : MonoBehaviour
    {
        [Header("본 레퍼런스")]
        public Transform rootBone;
        public Transform boneLFoot;
        public Transform boneRFoot;
        public Transform boneLArm;
        public Transform boneRArm;

        [Header("Idle 파라미터")]
        public float breathSpeed  = 1.0f;
        public float breathAmount = 0.035f;  // 위아래 (localPosition Y)
        public float swaySpeed    = 0.55f;
        public float swayAmount   = 0.018f;  // 좌우
        public float tiltSpeed    = 0.45f;
        public float tiltAmount   = 1.8f;    // 기울기 (degrees Z)

        // 발 고정용 월드 포지션
        private Vector3 _lFootWorld;
        private Vector3 _rFootWorld;

        // 루트 기준 포지션
        private Vector3 _rootBaseLocal;
        private Quaternion _rootBaseRot;

        void Start()
        {
            if (rootBone  == null) rootBone  = transform.Find("Root_Bone");
            if (boneLFoot == null) boneLFoot = rootBone?.Find("Bone_LFoot");
            if (boneRFoot == null) boneRFoot = rootBone?.Find("Bone_RFoot");
            if (boneLArm  == null) boneLArm  = rootBone?.Find("Bone_LArm");
            if (boneRArm  == null) boneRArm  = rootBone?.Find("Bone_RArm");

            if (rootBone == null) return;

            _rootBaseLocal = rootBone.localPosition;
            _rootBaseRot   = rootBone.localRotation;

            // 발 월드 위치 고정 저장
            if (boneLFoot != null) _lFootWorld = boneLFoot.position;
            if (boneRFoot != null) _rFootWorld = boneRFoot.position;
        }

        void LateUpdate()
        {
            if (rootBone == null) return;
            float t = Time.time;

            // ── Root_Bone 이동 (호흡 + 좌우 흔들림) ──
            float breathY = Mathf.Sin(t * breathSpeed)        * breathAmount;
            float swayX   = Mathf.Sin(t * swaySpeed)          * swayAmount;
            float tiltZ   = Mathf.Sin(t * tiltSpeed)          * tiltAmount;
            float bobY2   = Mathf.Sin(t * breathSpeed * 1.7f) * breathAmount * 0.3f;

            rootBone.localPosition = _rootBaseLocal + new Vector3(swayX, breathY + bobY2, 0f);
            rootBone.localRotation = _rootBaseRot *
                Quaternion.Euler(0f, 0f, tiltZ);

            // ── 발 월드 포지션 고정 (루트가 움직여도 발은 제자리) ──
            if (boneLFoot != null) boneLFoot.position = _lFootWorld;
            if (boneRFoot != null) boneRFoot.position = _rFootWorld;

            // ── 팔: 몸통 흔들림에 약간 딜레이 반응 ──
            if (boneLArm != null)
                boneLArm.localRotation = Quaternion.Euler(
                    0f, 0f, Mathf.Sin(t * swaySpeed + 0.3f) * (tiltAmount * 0.5f));
            if (boneRArm != null)
                boneRArm.localRotation = Quaternion.Euler(
                    0f, 0f, Mathf.Sin(t * swaySpeed + 0.3f) * -(tiltAmount * 0.5f));
        }
    }
}