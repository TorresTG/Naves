using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro; // For UI text

public class GameManager : MonoBehaviour
{
    public static int score;
    public GameObject asteroid; // Nibiru prefab
    public GameObject enemy;    // Enemy 1 prefab
    public GameObject enemy2;   // Enemy 2 prefab (nave espacial enemy2 con disparo diagonal)
    public GameObject powerup;
    public GameObject powerupAlt; // Prefab con la estrella de colores invertidos (disparo alternativo)
    public GameObject powerupVida; // Prefab con el corazón amarillo (recupera 1 punto de vida)

    public GameObject canvasGameOver;
    public TextMeshProUGUI textGameOver; // Drag the Text (TMP) here

    private float next_time_spawn;
    private float next_time_spawn_enemy;
    private float next_time_spanw_powerup;
    private float next_time_spawn_powerup_vida;
    
    private bool isGameOver = false;

    void Start()
    {
        next_time_spawn = Time.time + 2f;
        next_time_spawn_enemy = Time.time + 4f;
        next_time_spanw_powerup = Time.time + 15f; // Primer powerup un poco antes para dinamismo
        next_time_spawn_powerup_vida = Time.time + 15f; // Aparece después de los 15 segundos
        
        score = 0;
        isGameOver = false;
        Time.timeScale = 1;

#if UNITY_EDITOR
        if (powerupAlt == null)
        {
            powerupAlt = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabricado/PowerUpAlt.prefab");
        }
        if (powerupVida == null)
        {
            powerupVida = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabricado/PowerUpVida.prefab");
        }
#endif

        if(!PlayerPrefs.HasKey("max"))
        {
            PlayerPrefs.SetInt("max", 0);
        }

        if (canvasGameOver != null)
        {
            canvasGameOver.SetActive(false);
        }
    }

    void Update()
    {
        if (isGameOver) return;

        // Victoria al llegar a 200 puntos (Punto 9)
        if (score >= 200)
        {
            MostrarVictoria();
            return;
        }

        // Spawn PowerUp (Aleatorio entre PowerUp común y PowerUp alternativo)
        if (Time.time > next_time_spanw_powerup)
        {
            GameObject powerupAElegir = (powerupAlt != null && Random.value > 0.5f) ? powerupAlt : powerup;
            if (powerupAElegir != null)
            {
                Instantiate(powerupAElegir, new Vector2(Random.Range(-6f, 6f), Random.Range(-3.5f, 3.5f)), Quaternion.identity);
            }
            next_time_spanw_powerup = Time.time + Random.Range(18f, 30f); // Regular spawn rate
        }

        // Spawn PowerUp Vida (Corazón amarillo: cada 12 segundos tras los 15s iniciales, desaparece a los 5s)
        if (Time.time > next_time_spawn_powerup_vida)
        {
            if (powerupVida != null)
            {
                Instantiate(powerupVida, new Vector2(Random.Range(-6f, 6f), Random.Range(-3.5f, 3.5f)), Quaternion.identity);
            }
            next_time_spawn_powerup_vida = Time.time + 12f;
        }

        // Spawn Asteroid (Punto 6: Arriba y Abajo)
        if (Time.time > next_time_spawn)
        {
            float spawnY = Random.value > 0.5f ? 5.5f : -5.5f;
            Instantiate(asteroid, new Vector2(Random.Range(-9f, 9f), spawnY), Quaternion.identity);
            next_time_spawn = Time.time + Random.Range(1.6f, 2.6f);
        }

        // Spawn Enemy (Naves enemigas 1 y 2: Arriba y Abajo)
        if (Time.time > next_time_spawn_enemy)
        {
            float spawnY = Random.value > 0.5f ? 5.5f : -5.5f;
            GameObject enemyToSpawn = (enemy2 != null && Random.value > 0.5f) ? enemy2 : enemy;
            if (enemyToSpawn != null)
            {
                Instantiate(enemyToSpawn, new Vector2(Random.Range(-9f, 9f), spawnY), Quaternion.identity);
            }
            next_time_spawn_enemy = Time.time + Random.Range(0.5f, 3.5f);
        }
    }

    public void MostrarGameOver()
    {
        if (isGameOver) return;
        isGameOver = true;
        if (canvasGameOver != null)
        {
            canvasGameOver.SetActive(true);
            if (textGameOver != null) textGameOver.text = "Game Over";
        }
        // Time.timeScale = 0; // Opcional, pero mejor dejar que las cosas exploten
    }

    public void MostrarVictoria()
    {
        if (isGameOver) return;
        isGameOver = true;
        if (canvasGameOver != null)
        {
            canvasGameOver.SetActive(true);
            if (textGameOver != null) textGameOver.text = "¡VICTORIA!";
        }
    }

    public void BotonGameOver()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(0);
    }
}
