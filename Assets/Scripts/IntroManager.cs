using UnityEngine;

namespace SaveUs
{
    // IntroScene은 IntroAnimation.cs가 관리.
    // 이 스크립트는 BGM 페이드아웃만 담당.
    public class IntroManager : MonoBehaviour
    {
        void Start()
        {
            BgmManager.Instance?.FadeOutAndStop();
        }
    }
}
