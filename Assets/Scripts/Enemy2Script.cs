using UnityEngine;

public class Enemy2Script : MonoBehaviour
{
    private Vector2 velocity;
    private float next_move_time;
    private float next_spawn_eball;
    private int par_impar;
    private int hits;
    private SoundScript soundscript;

    public GameObject eball;

    void Start()
    {
        soundscript = Object.FindAnyObjectByType<SoundScript>();

        // Spawn bidireccional: arriba baja, abajo sube
        if (transform.position.y > 0)
        {
            velocity.y = -1.3f; // Desplazamiento hacia abajo
            transform.rotation = Quaternion.Euler(0, 0, 180f); // Orientar nave hacia abajo
        }
        else
        {
            velocity.y = 1.3f; // Desplazamiento hacia arriba
            transform.rotation = Quaternion.identity; // Orientar nave hacia arriba
        }

        par_impar = 1;
        next_move_time = Time.time;
        next_spawn_eball = Time.time + 2f;
        hits = 0;
    }

    void Update()
    {
        // Disparo de 2 balas diagonales
        if (Time.time > next_spawn_eball)
        {
            DispararBalasDiagonales();
            next_spawn_eball += Random.Range(2.5f, 4.5f);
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
        Vector3 spawnPos = transform.position + new Vector3(0, dirY * 0.5f, 0);

        // Bala 1: Diagonal hacia la izquierda
        GameObject b1 = Instantiate(eball, spawnPos, Quaternion.identity);
        if (b1.TryGetComponent<EballScript>(out var eballScript1))
        {
            Vector2 velDiagonalIzquierda = new Vector2(-2.8f, 4.2f * dirY);
            eballScript1.SetVelocity(velDiagonalIzquierda);
        }

        // Bala 2: Diagonal hacia la derecha
        GameObject b2 = Instantiate(eball, spawnPos, Quaternion.identity);
        if (b2.TryGetComponent<EballScript>(out var eballScript2))
        {
            Vector2 velDiagonalDerecha = new Vector2(2.8f, 4.2f * dirY);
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
            hits++;
            if (soundscript != null) soundscript.PlayAudioExplosion();
            Destroy(other);

            if (hits >= 5) // 5 disparos para destruirse
            {
                GameManager.score += 3;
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
