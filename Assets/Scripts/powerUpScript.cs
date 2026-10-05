using UnityEngine;

public class powerUpScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, 5+ Random.Range(10,20));
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
