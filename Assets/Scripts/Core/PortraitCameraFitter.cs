using UnityEngine;

namespace NumberMatch.Core
{
    [RequireComponent(typeof(Camera))]
    public class PortraitCameraFitter : MonoBehaviour
    {
        [SerializeField] private float targetWorldWidth = 5.625f;
        [SerializeField] private float targetWorldHeight = 10f;

        private Camera targetCamera;
        private int lastScreenWidth;
        private int lastScreenHeight;

        private void Awake()
        {
            targetCamera = GetComponent<Camera>();
            ApplyFit();
        }

        private void Update()
        {
            if (Screen.width != lastScreenWidth || Screen.height != lastScreenHeight)
            {
                ApplyFit();
            }
        }

        public void ApplyFit()
        {
            if (targetCamera == null || Screen.height <= 0)
            {
                return;
            }

            lastScreenWidth = Screen.width;
            lastScreenHeight = Screen.height;

            float screenAspect = (float)Screen.width / Screen.height;
            float targetAspect = targetWorldWidth / targetWorldHeight;

            if (screenAspect >= targetAspect)
            {
                targetCamera.orthographicSize = targetWorldHeight * 0.5f;
            }
            else
            {
                targetCamera.orthographicSize = (targetWorldWidth / screenAspect) * 0.5f;
            }
        }
    }
}
