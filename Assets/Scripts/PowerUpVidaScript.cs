using UnityEngine;

public class PowerUpVidaScript : MonoBehaviour
{
    [SerializeField] private float duracion = 5f;

    void Start()
    {
        // Se desaparece a los 5 segundos de aparecer
        Destroy(gameObject, duracion);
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
        if (player != null && player.vidas > 0)
        {
            player.CurarVida(1);
            Destroy(gameObject);
        }
    }
}
