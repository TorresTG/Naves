using UnityEngine;

public class BulletScript : MonoBehaviour
{

    Vector2 bullet_velocity;
   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // bullet_velocity.y = .5f;
        GetComponent<Rigidbody2D>().linearVelocity = transform.up * 8f;
      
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
