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
        HandleImpact(collision.gameObject);
    }

    void OnTriggerEnter2D(Collider2D collider)
    {
        HandleImpact(collider.gameObject);
    }

    private void HandleImpact(GameObject other)
    {
        // 1. Cancelacion mutua con balas del jugador
        if (other.CompareTag("bullet"))
        {
            Destroy(other);
            Destroy(gameObject);
            return;
        }

        // 2. Colisión con la nave del jugador
        PlayerScript player = other.GetComponentInParent<PlayerScript>();
        if (player != null)
        {
            player.RecibirDanio(gameObject); // La nave pierde vida y el disparo se destruye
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
