using Unity.VisualScripting;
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
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        soundscript = GameObject.FindGameObjectWithTag("soundmanager").GetComponent<SoundScript>();
        velocity.y = -0.01f;
        par_impar = 1;
        next_move_time = Time.time;
        next_spawn_eball = Time.time + 3;
        hits = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.time > next_spawn_eball)
        {
            Instantiate(eball,transform.position, Quaternion.identity);
            next_spawn_eball += Random.Range(1,5);
        }
        if(Time.time > next_move_time)
        {
            if (par_impar %2 == 0)
            {
                velocity.x = .04f;
            }
            else
            {
                velocity.x = -.04f;
            }
            par_impar++;
            next_move_time += 2;
        }
    }

     void OnCollisionEnter2D(Collision2D collision)
    {

        if (collision.gameObject.tag == "bullet")
        {

            hits++;
            soundscript.PlayAudioExplosion();
            
            if (hits == 1)
            {
            }
            if (hits == 2)
            {
            }
            if (hits == 3)
            {
            }
            if (hits == 4)
            {
                GameManager.score++;
                int max = PlayerPrefs.GetInt("max");
                if(GameManager.score > max)
                {
                    PlayerPrefs.SetInt("max", GameManager.score);
                }
                Destroy(gameObject);
            }



            Destroy(collision.gameObject);
        }
    }

    
    void FixedUpdate()
    {
        GetComponent<Rigidbody2D>().position += velocity;
    }
}
