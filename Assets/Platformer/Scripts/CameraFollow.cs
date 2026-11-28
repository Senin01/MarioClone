using UnityEngine;

namespace Platformer
{
    /// <summary>Side-scrolling camera that only moves forward, like classic platformers.</summary>
    [RequireComponent(typeof(Camera))]
    public class CameraFollow : MonoBehaviour
    {
        public const float ViewHeight = 15f;

        public static float LeftEdge { get; private set; }
        public static float RightEdge { get; private set; }

        Camera cam;
        Transform target;
        float levelWidth;

        void Awake()
        {
            cam = GetComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = ViewHeight * 0.5f;
        }

        public void Setup(Transform followTarget, float width)
        {
            target = followTarget;
            levelWidth = width;
            transform.position = new Vector3(-1000, transform.position.y, transform.position.z);
            Follow();
        }

        public void Clear() => target = null;

        void LateUpdate()
        {
            if (target != null) Follow();
        }

        void Follow()
        {
            float halfW = cam.orthographicSize * cam.aspect;
            float minX = halfW - 0.5f;
            float maxX = Mathf.Max(minX, levelWidth - 0.5f - halfW);
            float x = Mathf.Max(transform.position.x, target.position.x);
            x = Mathf.Clamp(x, minX, maxX);
            transform.position = new Vector3(x, ViewHeight * 0.5f - 0.5f, -10f);
            LeftEdge = x - halfW;
            RightEdge = x + halfW;
        }
    }
}
