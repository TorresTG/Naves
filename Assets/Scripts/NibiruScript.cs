using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Animations;

public class NibiruScript : MonoBehaviour
{

    Vector2 nibiru_velocity;

    public List<Sprite> sprites;
    int hits;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    SoundScript soundscript;
    void Start()
    {
        soundscript = GameObject.FindGameObjectWithTag("soundmanager").GetComponent<SoundScript>();

        float escala = Random.Range(0.2f, 0.4f);
        transform.localScale = new Vector2(escala, escala);

        float velocidad = Random.Range(0.009f, 0.13f);

        nibiru_velocity.y = -velocidad;
        hits = 0;

    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(Vector3.forward);

    }

    void OnCollisionEnter2D(Collision2D collision)
    {

        if (collision.gameObject.tag == "bullet")
        {

            hits++;
            soundscript.PlayAudioExplosion();
            
            if (hits == 1)
            {
                GetComponent<SpriteRenderer>().sprite = sprites[1];
            }
            if (hits == 2)
            {
                GetComponent<SpriteRenderer>().sprite = sprites[1];
            }
            if (hits == 3)
            {
                GetComponent<SpriteRenderer>().sprite = sprites[3];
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
        GetComponent<Rigidbody2D>().position += nibiru_velocity;
    }

    void OnBecameInvisible()
    {
        Destroy(gameObject);
    }
}
