using UnityEngine;

public class BulletScript : MonoBehaviour
{

    Vector2 bullet_velocity;
   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // La punta de la bala se orienta hacia transform.right (+X del sprite)
        GetComponent<Rigidbody2D>().linearVelocity = transform.right * 8f;
      
    }

    // Update is called once per frame
    void Update()
    {
        
    }

   

    void FixedUpdate()
    {
        // GetComponent<Rigidbody2D>().position += bullet_velocity;
    }
    

    void OnBecameInvisible() {
        Destroy(gameObject);
    }
}
