using UnityEngine;

public class RestantaShadow : MonoBehaviour
{
    private Transform _playerTransform;
    public float speed = 2.0f;

    void Start()
    {
        // Ne asigurăm că e 100% vizibilă din prima secundă
        GetComponent<SpriteRenderer>().color = Color.white;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) _playerTransform = player.transform;

        // O lăsăm să trăiască un minut
        Destroy(gameObject, 60f);
    }

    void Update()
    {
        if (_playerTransform != null)
            transform.position = Vector2.MoveTowards(transform.position, _playerTransform.position, speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<Player.Player>().MinusLive();
            Destroy(gameObject);
        }
    }
}