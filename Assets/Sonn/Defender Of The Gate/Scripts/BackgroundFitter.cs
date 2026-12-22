using UnityEngine;

namespace Sonn.DefenderOfTheGate
{
    [ExecuteAlways]
    [RequireComponent(typeof(SpriteRenderer))]
    public class BackgroundFitter : MonoBehaviour
    {
        public enum FitMode
        {
            /// <summary>
            /// Phủ kín toàn màn hình, giữ nguyên tỉ lệ ảnh (không bị viền đen ở mọi tỉ lệ ngang như 16:9, 19.5:9, 21:9, 4:3).
            /// </summary>
            Envelope,

            /// <summary>
            /// Khớp chính xác theo chiều ngang màn hình, giữ nguyên tỉ lệ ảnh.
            /// </summary>
            FitWidth,

            /// <summary>
            /// Khớp chính xác theo chiều dọc màn hình, giữ nguyên tỉ lệ ảnh.
            /// </summary>
            FitHeight,

            /// <summary>
            /// Kéo giãn khớp hoàn toàn cả chiều ngang và chiều dọc (có thể làm méo ảnh).
            /// </summary>
            Stretch
        }

        [Header("Settings")]
        [SerializeField] private Camera targetCamera;
        [SerializeField] private FitMode fitMode = FitMode.Envelope;
        [SerializeField] private bool centerToCamera = false;
        [SerializeField] private bool updateOnResize = true;

        private SpriteRenderer m_spriteRenderer;
        private int m_lastScreenWidth;
        private int m_lastScreenHeight;
        private float m_lastOrthoSize;
        private float m_lastAspect;

        private void Awake()
        {
            CacheComponents();
        }

        private void OnEnable()
        {
            CacheComponents();
            FitBackground();
        }

        private void Start()
        {
            FitBackground();
        }

        private void LateUpdate()
        {
            if (!updateOnResize)
            {
                return;
            }

            if (targetCamera == null)
            {
                targetCamera = Camera.main;
            }

            if (targetCamera == null)
            {
                return;
            }

            bool screenChanged = Screen.width != m_lastScreenWidth || Screen.height != m_lastScreenHeight;
            bool cameraChanged = !Mathf.Approximately(targetCamera.aspect, m_lastAspect) ||
                                 (targetCamera.orthographic && !Mathf.Approximately(targetCamera.orthographicSize, m_lastOrthoSize));

            if (screenChanged || cameraChanged)
            {
                FitBackground();
            }
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            CacheComponents();
            FitBackground();
        }
#endif

        private void CacheComponents()
        {
            if (m_spriteRenderer == null)
            {
                m_spriteRenderer = GetComponent<SpriteRenderer>();
            }

            if (targetCamera == null)
            {
                targetCamera = Camera.main;
            }
        }

        [ContextMenu("Fit Background Now")]
        public void FitBackground()
        {
            CacheComponents();

            if (m_spriteRenderer == null || m_spriteRenderer.sprite == null || targetCamera == null)
            {
                return;
            }

            Vector2 spriteSize = m_spriteRenderer.sprite.bounds.size;
            if (spriteSize.x <= 0f || spriteSize.y <= 0f)
            {
                return;
            }

            float worldHeight;
            float worldWidth;

            if (targetCamera.orthographic)
            {
                worldHeight = targetCamera.orthographicSize * 2f;
                worldWidth = worldHeight * targetCamera.aspect;
            }
            else
            {
                float distance = Mathf.Abs(transform.position.z - targetCamera.transform.position.z);
                worldHeight = 2f * distance * Mathf.Tan(targetCamera.fieldOfView * 0.5f * Mathf.Deg2Rad);
                worldWidth = worldHeight * targetCamera.aspect;
            }

            float scaleX = worldWidth / spriteSize.x;
            float scaleY = worldHeight / spriteSize.y;

            Vector3 newScale = transform.localScale;

            switch (fitMode)
            {
                case FitMode.Envelope:
                    float maxScale = Mathf.Max(scaleX, scaleY);
                    newScale.x = maxScale;
                    newScale.y = maxScale;
                    break;

                case FitMode.FitWidth:
                    newScale.x = scaleX;
                    newScale.y = scaleX;
                    break;

                case FitMode.FitHeight:
                    newScale.x = scaleY;
                    newScale.y = scaleY;
                    break;

                case FitMode.Stretch:
                    newScale.x = scaleX;
                    newScale.y = scaleY;
                    break;
            }

            if (transform.parent != null)
            {
                Vector3 parentScale = transform.parent.lossyScale;
                if (!Mathf.Approximately(parentScale.x, 0f)) newScale.x /= parentScale.x;
                if (!Mathf.Approximately(parentScale.y, 0f)) newScale.y /= parentScale.y;
            }

            transform.localScale = newScale;

            if (centerToCamera)
            {
                Vector3 camPos = targetCamera.transform.position;
                transform.position = new Vector3(camPos.x, camPos.y, transform.position.z);
            }

            m_lastScreenWidth = Screen.width;
            m_lastScreenHeight = Screen.height;
            m_lastAspect = targetCamera.aspect;
            m_lastOrthoSize = targetCamera.orthographicSize;
        }
    }
}
