using System;
using UnityEngine;


public class PlayerScript : MonoBehaviour
{
    public GameObject bullet;
    public GameObject bullets;
    Vector2 player_velocity;

    int tipo_disparo;

    public SoundScript soundScript;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        tipo_disparo = 1;
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 mouse_pos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        Vector3 direccion = (mouse_pos - transform.position);

        float angle = Mathf.Atan2(direccion.y, direccion.x) * Mathf.Rad2Deg - 90;

        transform.rotation = Quaternion.Euler(0, 0, angle);


        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            player_velocity.y = .09f;
        }

        if (Input.GetKeyDown(KeyCode.DownArrow))
        {

            player_velocity.y = -.09f;
        }

        if (Input.GetKeyDown(KeyCode.RightArrow))
        {

            player_velocity.x = .09f;
        }

        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {

            player_velocity.x = -.09f;
        }

        if (Input.GetKeyUp(KeyCode.UpArrow) || Input.GetKeyUp(KeyCode.DownArrow))
        {

            player_velocity.y = 0;
        }

        if (Input.GetKeyUp(KeyCode.LeftArrow) || Input.GetKeyUp(KeyCode.RightArrow))
        {
            if ((!Input.GetKeyUp(KeyCode.LeftArrow)) && (!Input.GetKeyUp(KeyCode.RightArrow)))
            {
                player_velocity.x = 0;
            }
        }

        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            soundScript.PlayAudioDisparo();
            Instantiate(bullet, transform.position, transform.rotation);

            if (tipo_disparo == 1)
            {
                Instantiate(bullet, transform.position, transform.rotation);
                soundScript.PlayAudioDisparo();
            }
            else
            {
                if(tipo_disparo == 1)
                {
                    Instantiate(bullets, transform.position, transform.rotation);
                soundScript.PlayAudioDisparo();
                }
                
            }
        }


    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "powerup")
        {
            tipo_disparo = 1;
            Destroy(collision.gameObject);
            

        }
    }

    void FixedUpdate()
    {
        GetComponent<Rigidbody2D>().position += player_velocity;
    }
}
