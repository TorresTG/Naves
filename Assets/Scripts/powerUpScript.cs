using UnityEngine;

public class powerUpScript : MonoBehaviour
{
    public int tipoPowerUp = 2; // 2 = Disparo múltiple, 3 = Disparo alternativo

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
            player.ActivarPowerUp(tipoPowerUp);
            Destroy(gameObject);     // El powerUp desaparece al ser recogido
        }
    }
}
