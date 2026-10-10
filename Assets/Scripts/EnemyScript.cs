using UnityEngine;

public class EnemyScript : MonoBehaviour
{
    Vector2 velocity;
    float next_move_time;
    float next_spawn_eball;
    int par_impar;
    int hits;
    SoundScript soundscript;

    public GameObject eball;
    
    void Start()
    {
        soundscript = FindAnyObjectByType<SoundScript>();
        
        // Spawn bidireccional
        if (transform.position.y > 0)
        {
            velocity.y = -0.4f; // Bajar
        }
        else
        {
            velocity.y = 0.4f; // Subir
        }
        
        par_impar = 1;
        next_move_time = Time.time;
        next_spawn_eball = Time.time + 1;
        hits = 0;
    }

    void Update()
    {
        if (Time.time > next_spawn_eball)
        {
            GameObject b = Instantiate(eball, transform.position, Quaternion.identity);
            
            // Pasar la direccion general a la bala enemiga para que baje o suba segun la nave
            if (b.TryGetComponent<EballScript>(out var eballScript))
            {
                eballScript.SetDirection(Mathf.Sign(velocity.y));
            }

            next_spawn_eball += Random.Range(1.2f, 1.9f);
        }

        if (Time.time > next_move_time)
        {
            if (par_impar % 2 == 0)
            {
                velocity.x = 4f;
            }
            else
            {
                velocity.x = -4f;
            }
            par_impar++;
            next_move_time += 1.5f;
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
                Destroy(other); // Bala normal se destruye
            }

            hits++;
            if (soundscript != null) soundscript.PlayAudioExplosion();
            
            if (hits >= 5) // Punto 9: 5 disparos para morir
            {
                GameManager.score += 5; // Punto 9: Otorga 3 puntos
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
            player.RecibirDanio(gameObject); // La nave pierde vida y la nave enemiga se destruye
        }
    }

    void FixedUpdate()
    {
        GetComponent<Rigidbody2D>().position += velocity * Time.fixedDeltaTime;
    }

    void OnBecameInvisible()
    {
        Destroy(gameObject);
    }
}
