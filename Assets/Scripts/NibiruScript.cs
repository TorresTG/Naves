using UnityEngine;
using System.Collections.Generic;

public class NibiruScript : MonoBehaviour
{
    Vector2 nibiru_velocity;
    public List<Sprite> sprites;
    int hits;
    SoundScript soundscript;

    void Start()
    {
        soundscript = FindAnyObjectByType<SoundScript>();

        float escala = Random.Range(0.2f, 0.4f);
        transform.localScale = new Vector2(escala, escala);

        float velocidad = Random.Range(1f, 5f); // Use units per second

        // Spawn bidireccional basado en la posición Y
        if (transform.position.y > 0)
        {
            nibiru_velocity.y = -velocidad;
        }
        else
        {
            nibiru_velocity.y = velocidad;
        }
        hits = 0;
    }

    void Update()
    {
        transform.Rotate(0, 0, 50f * Time.deltaTime);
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
        // 1. Impacto con balas del jugador
        if (other.CompareTag("bullet"))
        {
            PiercingBulletScript piercing = other.GetComponent<PiercingBulletScript>();
            if (piercing != null)
            {
                if (!piercing.RegistrarImpacto(gameObject))
                {
                    return; // Ya fue impactado por esta misma bala
                }
            }
            else
            {
                Destroy(other); // Destruir la bala normal
            }

            hits++;
            if (soundscript != null) soundscript.PlayAudioExplosion();
            
            if (hits == 1 && sprites.Count > 1)
            {
                GetComponent<SpriteRenderer>().sprite = sprites[1];
            }
            else if (hits == 2 && sprites.Count > 2)
            {
                GetComponent<SpriteRenderer>().sprite = sprites[2];
            }
            else if (hits >= 3) // Destruir al 3er disparo (Punto 9)
            {
                GameManager.score += 2;
                int max = PlayerPrefs.GetInt("max", 0);
                if (GameManager.score > max)
                {
                    PlayerPrefs.SetInt("max", GameManager.score);
                }
                Destroy(gameObject);
            }
            return;
        }

        // 2. Colisión con la nave del jugador
        PlayerScript player = other.GetComponentInParent<PlayerScript>();
        if (player != null)
        {
            player.RecibirDanio(gameObject); // La nave pierde vida y el asteroide se destruye
        }
    }

    void FixedUpdate()
    {
        GetComponent<Rigidbody2D>().position += nibiru_velocity * Time.fixedDeltaTime;
    }

    void OnBecameInvisible()
    {
        Destroy(gameObject);
    }
}
