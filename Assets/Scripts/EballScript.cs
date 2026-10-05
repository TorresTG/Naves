using UnityEngine;

public class EballScript : MonoBehaviour
{
    private Vector2 velocity;
    private float dirY = -1f; // Default down

    public void SetDirection(float sign)
    {
        dirY = sign;
    }

    void Start()
    {
        velocity.y = 5f * dirY; // Usar unidades por segundo y direccion
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Cancelacion mutua de balas
        if (collision.gameObject.CompareTag("bullet"))
        {
            Destroy(collision.gameObject);
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.gameObject.CompareTag("bullet"))
        {
            Destroy(collider.gameObject);
            Destroy(gameObject);
        }
    }

    void FixedUpdate()
    {
        GetComponent<Rigidbody2D>().position += velocity * Time.fixedDeltaTime;
    }

    void OnBecameInvisible()
    {
        Destroy(gameObject); // Evitar memory leak
    }
}
