using UnityEngine;

public class EballScript : MonoBehaviour
{
    private Vector2 velocity;
    private float dirY = -1f; // Default down
    private bool customVelocitySet = false;

    public void SetDirection(float sign)
    {
        dirY = sign;
        if (!customVelocitySet)
        {
            velocity = new Vector2(0f, 5f * dirY);
        }
    }

    public void SetVelocity(Vector2 customVel)
    {
        velocity = customVel;
        customVelocitySet = true;
    }

    void Start()
    {
        if (!customVelocitySet)
        {
            velocity = new Vector2(0f, 5f * dirY);
        }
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
            PiercingBulletScript piercing = other.GetComponent<PiercingBulletScript>();
            if (piercing != null)
            {
                if (!piercing.RegistrarImpacto(gameObject))
                {
                    return;
                }
            }
            else
            {
                Destroy(other);
            }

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
