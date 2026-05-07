using UnityEngine;

namespace SaveUs
{
    public class FloatBob : MonoBehaviour
    {
        public float amplitude = 9f;
        public float speed     = 1.2f;

        private Vector3 _origin;

        void Start()  => _origin = transform.localPosition;

        void Update()
        {
            float y = Mathf.Sin(Time.time * speed * Mathf.PI * 2f) * amplitude;
            transform.localPosition = _origin + new Vector3(0f, y, 0f);
        }
    }
}
