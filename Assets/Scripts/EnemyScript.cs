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
        soundscript = FindFirstObjectByType<SoundScript>();
        
        // Spawn bidireccional
        if (transform.position.y > 0)
        {
            velocity.y = -1.5f; // Bajar
        }
        else
        {
            velocity.y = 1.5f; // Subir
        }
        
        par_impar = 1;
        next_move_time = Time.time;
        next_spawn_eball = Time.time + 3;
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

            next_spawn_eball += Random.Range(2f, 4f);
        }

        if (Time.time > next_move_time)
        {
            if (par_impar % 2 == 0)
            {
                velocity.x = 2f;
            }
            else
            {
                velocity.x = -2f;
            }
            par_impar++;
            next_move_time += 1.5f;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("bullet"))
        {
            hits++;
            if (soundscript != null) soundscript.PlayAudioExplosion();
            Destroy(collision.gameObject); // Destruir la bala
            
            if (hits >= 5) // Punto 9: 5 disparos para morir
            {
                GameManager.score += 3; // Punto 9: Otorga 3 puntos
                int max = PlayerPrefs.GetInt("max", 0);
                if(GameManager.score > max)
                {
                    PlayerPrefs.SetInt("max", GameManager.score);
                }
                Destroy(gameObject);
            }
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
