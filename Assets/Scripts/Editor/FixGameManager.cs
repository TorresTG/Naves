using UnityEngine;
using UnityEditor;
using TMPro;

public class FixGameManager : MonoBehaviour
{
    [MenuItem("Tools/Fix GameManager and Game Setup")]
    public static void Fix()
    {
        // 1. Corregir referencias de GameManager
        GameManager gm = Object.FindAnyObjectByType<GameManager>();
        if (gm != null)
        {
            GameObject nibiru = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabricado/Nibiru.prefab");
            GameObject enemy = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabricado/enemy.prefab");
            GameObject enemy2 = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabricado/enemy2.prefab");
            GameObject powerup = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabricado/PowerUp.prefab");
            GameObject powerupAlt = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabricado/PowerUpAlt.prefab");
            GameObject powerupVida = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabricado/PowerUpVida.prefab");
            GameObject laser = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabricado/eballLaser.prefab");

            if (enemy2 != null && laser != null)
            {
                var e2Script = enemy2.GetComponent<Enemy2Script>();
                if (e2Script != null)
                {
                    e2Script.eball = laser;
                    EditorUtility.SetDirty(enemy2);
                }
            }
            
            gm.asteroid = nibiru;
            gm.enemy = enemy;
            gm.enemy2 = enemy2;
            gm.powerup = powerup;
            gm.powerupAlt = powerupAlt;
            gm.powerupVida = powerupVida;

            GameObject canvasGO = GameObject.Find("CanvasGameOver");
            if (canvasGO != null)
            {
                gm.canvasGameOver = canvasGO;
                var tmp = canvasGO.GetComponentInChildren<TextMeshProUGUI>();
                if (tmp != null) gm.textGameOver = tmp;
            }
            
            EditorUtility.SetDirty(gm);
        }

        // 2. Corregir referencias y físicas del Jugador
        PlayerScript player = Object.FindAnyObjectByType<PlayerScript>();
        if (player != null)
        {
            Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                // Cinemático con contactos completos: detecta todas las colisiones sin sufrir desvíos por físicas al disparar
                rb.bodyType = RigidbodyType2D.Kinematic;
                rb.useFullKinematicContacts = true;
                rb.constraints = RigidbodyConstraints2D.FreezeRotation;
                rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
                EditorUtility.SetDirty(rb);
            }

            GameObject bullet = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabricado/bullet.prefab");
            GameObject bullets = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabricado/Bullets.prefab");
            GameObject piercingBullet = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabricado/piercingBullet.prefab");
            if (bullet != null) player.bullet = bullet;
            if (bullets != null) player.bullets = bullets;
            if (piercingBullet != null) player.piercingBullet = piercingBullet;

            EditorUtility.SetDirty(player);
        }

        // 3. Corregir VidasScript (Iconos de Corazón e Indicador de Disparo)
        VidasScript vidasScript = Object.FindAnyObjectByType<VidasScript>();
        if (vidasScript != null)
        {
            if (player != null) vidasScript.player = player;

            // Cargar el sprite imagencorazon
            Object[] subAssets = AssetDatabase.LoadAllAssetsAtPath("Assets/IMG/imagencorazon.png");
            foreach (var asset in subAssets)
            {
                if (asset is Sprite sprite)
                {
                    vidasScript.corazonSprite = sprite;
                    break;
                }
            }

            vidasScript.CrearIconosCorazon();
            vidasScript.CrearIndicadorDisparoSiFalta();
            EditorUtility.SetDirty(vidasScript);
        }

        // 4. Limpiar objetos antiguos si existieran en escena
        GameObject oldTitle = GameObject.Find("Title Vidas");
        if (oldTitle != null) DestroyImmediate(oldTitle);

        GameObject oldText = GameObject.Find("Text Vidas");
        if (oldText != null) DestroyImmediate(oldText);

        if (gm != null)
        {
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(gm.gameObject.scene);
        }

        Debug.Log("¡Todo el juego ha sido verificado y configurado con los corazones de vida correctamente!");
    }
}
