using UnityEngine;

namespace SaveUs
{
    /// <summary>
    /// 구름 이동 + 화면 밖 나가면 반대편으로 리셋
    /// 나중에 Cloud_Mesh 하위 오브젝트를 실제 모델로 교체하면 됨
    /// </summary>
    public class CloudMover : MonoBehaviour
    {
        [Header("이동 설정")]
        public float speed = 1.5f;          // 이동 속도 (x축)
        public float leftBound  = -25f;     // 왼쪽 경계
        public float rightBound =  25f;     // 오른쪽 경계

        void Update()
        {
            transform.position += Vector3.right * speed * Time.deltaTime;

            // 오른쪽 경계 벗어나면 왼쪽 끝으로 리셋
            if (transform.position.x > rightBound)
            {
                var p = transform.position;
                p.x = leftBound;
                transform.position = p;
            }
        }
    }
}