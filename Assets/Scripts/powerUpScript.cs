using UnityEngine;

public class powerUpScript : MonoBehaviour
{
    void Start()
    {
        // El powerup dura entre 15 y 25 segundos antes de desaparecer si no es recogido
        Destroy(gameObject, 15f + Random.Range(0f, 10f));
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        CheckRecogida(other.gameObject);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        CheckRecogida(collision.gameObject);
    }

    private void CheckRecogida(GameObject obj)
    {
        PlayerScript player = obj.GetComponentInParent<PlayerScript>();
        if (player != null)
        {
            player.tipo_disparo = 2; // Activar disparo triple
            Destroy(gameObject);     // El powerUp desaparece al ser recogido
        }
    }
}
