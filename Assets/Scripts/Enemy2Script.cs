using UnityEngine;

public class Enemy2Script : MonoBehaviour
{
    private Vector2 velocity;
    private float next_move_time;
    private float next_spawn_eball;
    private int par_impar;
    private int hits;
    private SoundScript soundscript;

    public GameObject eball; // Prefab EballLaser

    void Start()
    {
        soundscript = Object.FindAnyObjectByType<SoundScript>();

        // Spawn bidireccional: arriba baja, abajo sube
        if (transform.position.y > 0)
        {
            velocity.y = -0.4f; // Desplazamiento hacia abajo
            transform.rotation = Quaternion.Euler(0, 0, 180f); // Orientar nave hacia abajo
        }
        else
        {
            velocity.y = 0.4f; // Desplazamiento hacia arriba
            transform.rotation = Quaternion.identity; // Orientar nave hacia arriba
        }

        par_impar = 1;
        next_move_time = Time.time;
        next_spawn_eball = Time.time + 2f;
        hits = 0;
    }

    void Update()
    {
        // Disparo de 2 balas láser diagonales
        if (Time.time > next_spawn_eball)
        {
            DispararBalasDiagonales();
            next_spawn_eball += Random.Range(2.0f, 4.0f);
        }

        // Movimiento lateral en zigzag
        if (Time.time > next_move_time)
        {
            velocity.x = (par_impar % 2 == 0) ? 2f : -2f;
            par_impar++;
            next_move_time += 1.5f;
        }
    }

    private void DispararBalasDiagonales()
    {
        if (eball == null) return;

        float dirY = Mathf.Sign(velocity.y);
        Vector3 spawnPos = transform.position + new Vector3(0, dirY * 0.6f, 0);

        // Vectores diagonales
        Vector2 velDiagonalIzquierda = new Vector2(-2.8f, 4.2f * dirY);
        Vector2 velDiagonalDerecha = new Vector2(2.8f, 4.2f * dirY);

        // Calcular rotación para que el láser apunte en la dirección de vuelo
        float anguloIzq = Mathf.Atan2(velDiagonalIzquierda.y, velDiagonalIzquierda.x) * Mathf.Rad2Deg;
        float anguloDer = Mathf.Atan2(velDiagonalDerecha.y, velDiagonalDerecha.x) * Mathf.Rad2Deg;

        // Bala 1: Diagonal hacia la izquierda con rotación orientada
        GameObject b1 = Instantiate(eball, spawnPos, Quaternion.Euler(0, 0, anguloIzq));
        if (b1.TryGetComponent<EballScript>(out var eballScript1))
        {
            eballScript1.SetVelocity(velDiagonalIzquierda);
        }

        // Bala 2: Diagonal hacia la derecha con rotación orientada
        GameObject b2 = Instantiate(eball, spawnPos, Quaternion.Euler(0, 0, anguloDer));
        if (b2.TryGetComponent<EballScript>(out var eballScript2))
        {
            eballScript2.SetVelocity(velDiagonalDerecha);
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
        // 1. Impacto con proyectil del jugador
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
                Destroy(other);
            }

            hits++;
            if (soundscript != null) soundscript.PlayAudioExplosion();

            if (hits >= 5) // 5 disparos para destruirse
            {
                GameManager.score += 5;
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
            player.RecibirDanio(gameObject); // La nave pierde vida y este enemigo se destruye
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
