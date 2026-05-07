using System.Collections;
using UnityEngine;

namespace SaveUs
{
    public class CharacterEscape : MonoBehaviour
    {
        public enum CharType { Kirby, Pikachu }

        [Header("캐릭터 설정")]
        public CharType charType   = CharType.Kirby;
        public float    runSpeed   = 4.5f;
        public float    phase1Dist = 5.5f;
        public float    turnDuration = 0.35f;

        [Header("발걸음 사운드")]
        public AudioClip[] footstepClips;
        public float footstepInterval = 0.28f;

        // ── Kirby 본 ──
        private Transform _kRoot, _kLArm, _kRArm, _kLFoot, _kRFoot;
        private Vector3   _kRootBase, _kLFootBase, _kRFootBase;

        // ── Pikachu 본 ──
        private Transform _pSpine1, _pSpine2;
        private Transform _pLThigh, _pRThigh, _pLLeg, _pRLeg;
        private Transform _pLSh,    _pRSh,    _pLArm, _pRArm;
        private Quaternion _bSpine1, _bSpine2;
        private Quaternion _bLThigh, _bRThigh, _bLLeg, _bRLeg;
        private Quaternion _bLSh,    _bRSh,    _bLArm, _bRArm;

        private Transform   _model;
        private bool        _running = false;
        private AudioSource _audio;
        private float       _footTimer = 0f;

        void Start()
        {
            _model = charType == CharType.Kirby
                ? transform.Find("Kirby_Model")
                : transform.Find("Pikachu_Model");

            _audio = gameObject.AddComponent<AudioSource>();
            _audio.spatialBlend = 0f;
            _audio.playOnAwake  = false;

            if (charType == CharType.Kirby) InitKirbyBones();
            else                            InitPikachuBones();
        }

        void InitKirbyBones()
        {
            if (_model == null) return;
            var root = _model.Find("Root_Bone");
            if (root == null) return;
            _kRoot  = root;
            _kLArm  = root.Find("Bone_LArm");
            _kRArm  = root.Find("Bone_RArm");
            _kLFoot = root.Find("Bone_LFoot");
            _kRFoot = root.Find("Bone_RFoot");
            _kRootBase  = root.localPosition;
            if (_kLFoot != null) _kLFootBase = _kLFoot.localPosition;
            if (_kRFoot != null) _kRFootBase = _kRFoot.localPosition;
        }

        void InitPikachuBones()
        {
            if (_model == null) return;
            var smr = _model.GetComponentInChildren<SkinnedMeshRenderer>();
            if (smr == null) return;
            foreach (var b in smr.bones)
            {
                if (b == null) continue;
                switch (b.name)
                {
                    case "Spine1":    _pSpine1 = b; _bSpine1 = b.localRotation; break;
                    case "Spine2":    _pSpine2 = b; _bSpine2 = b.localRotation; break;
                    case "LThigh":    _pLThigh = b; _bLThigh = b.localRotation; break;
                    case "RThigh":    _pRThigh = b; _bRThigh = b.localRotation; break;
                    case "LLeg":      _pLLeg   = b; _bLLeg   = b.localRotation; break;
                    case "RLeg":      _pRLeg   = b; _bRLeg   = b.localRotation; break;
                    case "LShoulder": _pLSh    = b; _bLSh    = b.localRotation; break;
                    case "RShoulder": _pRSh    = b; _bRSh    = b.localRotation; break;
                    case "LArm":      _pLArm   = b; _bLArm   = b.localRotation; break;
                    case "RArm":      _pRArm   = b; _bRArm   = b.localRotation; break;
                }
            }
        }

        public void StartEscape()
        {
            if (_running) return;
            _running = true;

            var ki = _model != null ? _model.GetComponent<KirbyIdle>()   : null;
            var pi = _model != null ? _model.GetComponent<PikachuIdle>() : null;
            if (ki != null) ki.enabled  = false;
            if (pi != null) pi.enabled  = false;

            StartCoroutine(EscapeRoutine());
        }

        IEnumerator EscapeRoutine()
        {
            // Phase 1: 카메라 방향(-Z)으로 달리기
            float dist = 0f;
            while (dist < phase1Dist)
            {
                float dt = Time.deltaTime;
                transform.Translate(Vector3.back * runSpeed * dt, Space.World);
                dist += runSpeed * dt;
                yield return null;
            }

            // Phase 2: 방향 전환 (캐릭터 기준 오른쪽/왼쪽)
            // 캐릭터가 -Z를 향할 때 (rotation 180°):
            //   캐릭터 오른쪽 = 월드 -X, 캐릭터 왼쪽 = 월드 +X
            // 커비 → 오른쪽 = -X, 피카츄 → 왼쪽 = +X
            Vector3 sideDir = charType == CharType.Kirby ? Vector3.left : Vector3.right;
            float   targetY = charType == CharType.Kirby ? 270f         : 90f;
            float   startY  = _model != null ? _model.localEulerAngles.y : 180f;

            for (float tt = 0f; tt < turnDuration; tt += Time.deltaTime)
            {
                float p = tt / turnDuration;
                if (_model != null)
                    _model.localEulerAngles = new Vector3(0f, Mathf.LerpAngle(startY, targetY, p), 0f);
                transform.Translate(sideDir * runSpeed * 0.5f * Time.deltaTime, Space.World);
                yield return null;
            }
            if (_model != null) _model.localEulerAngles = new Vector3(0f, targetY, 0f);

            // Phase 3: 옆으로 달려 화면 밖으로
            float sideTime = 0f;
            while (sideTime < 6f)
            {
                transform.Translate(sideDir * runSpeed * Time.deltaTime, Space.World);
                sideTime += Time.deltaTime;
                yield return null;
            }
            gameObject.SetActive(false);
        }

        void LateUpdate()
        {
            if (!_running) return;
            float t = Time.time;

            // 발걸음 사운드
            _footTimer += Time.deltaTime;
            if (_footTimer >= footstepInterval && footstepClips != null && footstepClips.Length > 0)
            {
                _footTimer = 0f;
                var clip = footstepClips[Random.Range(0, footstepClips.Length)];
                if (clip != null) _audio.PlayOneShot(clip, 0.6f);
            }

            if (charType == CharType.Kirby) AnimateKirby(t);
            else                            AnimatePikachu(t);
        }

        void AnimateKirby(float t)
        {
            float freq = 9f;
            if (_kRoot != null)
            {
                _kRoot.localPosition = _kRootBase + new Vector3(0f, Mathf.Abs(Mathf.Sin(t*freq))*0.07f, 0f);
                _kRoot.localRotation = Quaternion.Euler(-15f, 0f, 0f);
            }
            float stepL =  Mathf.Sin(t * freq);
            float stepR = -Mathf.Sin(t * freq);
            if (_kLFoot != null)
                _kLFoot.localPosition = _kLFootBase + new Vector3(0f, Mathf.Max(0f,stepL)*0.13f, stepL*0.07f);
            if (_kRFoot != null)
                _kRFoot.localPosition = _kRFootBase + new Vector3(0f, Mathf.Max(0f,stepR)*0.13f, stepR*0.07f);
            if (_kLArm != null) _kLArm.localRotation = Quaternion.Euler(0f, 0f,  stepL*30f);
            if (_kRArm != null) _kRArm.localRotation = Quaternion.Euler(0f, 0f, -stepL*30f);
        }

        void AnimatePikachu(float t)
        {
            float swing = Mathf.Sin(t * 9f);
            if (_pSpine1 != null) _pSpine1.localRotation = _bSpine1 * Quaternion.Euler(-12f, 0f, 0f);
            if (_pSpine2 != null) _pSpine2.localRotation = _bSpine2 * Quaternion.Euler(-10f, 0f, 0f);
            if (_pLThigh != null) _pLThigh.localRotation = _bLThigh * Quaternion.Euler( swing*38f, 0f, 0f);
            if (_pRThigh != null) _pRThigh.localRotation = _bRThigh * Quaternion.Euler(-swing*38f, 0f, 0f);
            if (_pLLeg   != null) _pLLeg.localRotation   = _bLLeg   * Quaternion.Euler( Mathf.Max(0f,-swing)*25f, 0f, 0f);
            if (_pRLeg   != null) _pRLeg.localRotation   = _bRLeg   * Quaternion.Euler( Mathf.Max(0f, swing)*25f, 0f, 0f);
            if (_pLSh    != null) _pLSh.localRotation    = _bLSh    * Quaternion.Euler(-swing*30f, 0f, 0f);
            if (_pRSh    != null) _pRSh.localRotation    = _bRSh    * Quaternion.Euler( swing*30f, 0f, 0f);
            if (_pLArm   != null) _pLArm.localRotation   = _bLArm   * Quaternion.Euler(-swing*15f, 0f, 0f);
            if (_pRArm   != null) _pRArm.localRotation   = _bRArm   * Quaternion.Euler( swing*15f, 0f, 0f);
        }
    }
}