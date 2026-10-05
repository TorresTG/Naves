using UnityEngine;
using UnityEngine.SceneManagement;
 

public class GameManager : MonoBehaviour
{

    public static int score;
    public GameObject asteroid;
    public GameObject powerup;

    float next_time_spawn;

    float next_time_spanw_powerup;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        next_time_spawn = Time.time;
        score = 0;

        next_time_spanw_powerup = Time.time;
        if(!PlayerPrefs.HasKey("max"))
        {
            PlayerPrefs.SetInt("max",0);
        }

    }

    // Update is called once per frame
    void Update()
    {

        if (Time.time > next_time_spanw_powerup)
        {
            Instantiate(powerup, new Vector2(Random.Range(7,-7), Random.Range(4,-4)), Quaternion.identity);
            next_time_spanw_powerup += Random.Range(3, 7);
        }
        if(Time.time > next_time_spawn)
        {
            Instantiate(asteroid, new Vector2(Random.Range(-7,7),5), 
            Quaternion.identity);
            
            next_time_spawn= next_time_spawn+Random.Range(0.1f,2);
        }
    }

    public void BotonGameOver()
    {
        SceneManager.LoadScene(0);
    }
}
