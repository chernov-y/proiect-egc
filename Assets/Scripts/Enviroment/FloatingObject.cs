using UnityEngine;

public class FloatingObject : MonoBehaviour
{
    public float amplitude = 0.2f; // Амплитуда колебаний
    public float speed = 1f;       // Скорость колебаний
    public float smoothness = 5f;  // Плавность движения

    private Vector3 startPos;
    private float targetY;
    private float phaseOffset;     // Случайный сдвиг фазы для асинхронности

    void Start()
    {
        startPos = transform.position;
        phaseOffset = Random.Range(0f, Mathf.PI * 2f); // Случайный сдвиг от 0 до 2π
    }

    void Update()
    {
        // С фазовым сдвигом
        targetY = startPos.y + Mathf.Sin(Time.time * speed + phaseOffset) * amplitude;

        // Плавное приближение к целевой позиции
        Vector3 currentPosition = transform.position;
        currentPosition.y = Mathf.Lerp(currentPosition.y, targetY, Time.deltaTime * smoothness);

        transform.position = currentPosition;
    }
}