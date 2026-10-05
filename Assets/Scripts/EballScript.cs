using Unity.VisualScripting;
using UnityEngine;


public class EballScript : MonoBehaviour
{
    Vector2 velocity;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        velocity.y = - 0.05f;
        
    }


 void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "bullet")
        {
            Destroy(gameObject);
           Destroy(collision.gameObject);
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }

    void FixedUpdate()
    {
        GetComponent<Rigidbody2D>().position += velocity;

    }
}
