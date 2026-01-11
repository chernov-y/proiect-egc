using UnityEngine;

namespace Platform
{
    public class MovingPlatformController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private bool movingX = true;

        [Header("Use Amplitude Instead of Manual Limits")]
        [SerializeField] private bool useAmplitude = false;
        [SerializeField] private float amplitude = 1f;

        [Header("X-Limits")]
        [SerializeField] private float startPosX;
        [SerializeField] private float endPosX;

        [Header("Y-Limits")]
        [SerializeField] private float startPosY;
        [SerializeField] private float endPosY;
        
        [Header("Speed")]
        [Tooltip("Cycle Time in seconds")]
        [SerializeField] private float cycleTime = 2f;

        private Vector3 initialPosition;

        private void Start()
        {
            initialPosition = transform.position;

            // Если используется амплитуда, пересчитываем границы автоматически
            if (useAmplitude)
            {
                if (movingX)
                {
                    startPosX = initialPosition.x - amplitude / 2f;
                    endPosX = initialPosition.x + amplitude / 2f;
                }
                else
                {
                    startPosY = initialPosition.y - amplitude / 2f;
                    endPosY = initialPosition.y + amplitude / 2f;
                }
            }
        }

        private void FixedUpdate()
        {
            if (cycleTime <= 0f) return;

            float t = Mathf.PingPong(Time.time / cycleTime, 1f);
            t = Mathf.SmoothStep(0f, 1f, t);

            if (movingX)
            {
                float x = Mathf.Lerp(startPosX, endPosX, t);
                transform.position = new Vector3(x, transform.position.y, transform.position.z);
            }
            else
            {
                float y = Mathf.Lerp(startPosY, endPosY, t);
                transform.position = new Vector3(transform.position.x, y, transform.position.z);
            }
        }
    }
}
