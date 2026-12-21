using UnityEngine;
namespace Tofools
{
    public class CameraFollow : MonoBehaviour
    {
        public Transform target;
        public float minX, maxX;
        Camera cam; Vector3 vel;

        void Awake() { cam = GetComponent<Camera>(); }

        Vector3 Goal()
        {
            float halfW = cam.orthographicSize * cam.aspect;
            float lo = minX + halfW, hi = Mathf.Max(lo, maxX - halfW);
            float x = Mathf.Clamp(target.position.x + 1f, lo, hi);
            float y = Mathf.Max(target.position.y + 1.5f, 1.5f);
            return new Vector3(x, y, -10f);
        }

        public void Snap() { if (target != null) transform.position = Goal(); }

        void LateUpdate()
        {
            if (target == null) return;
            transform.position = Vector3.SmoothDamp(transform.position, Goal(), ref vel, 0.15f);
        }
    }
}
