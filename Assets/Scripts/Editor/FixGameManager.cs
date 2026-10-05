using UnityEngine;
using UnityEditor;

public class FixGameManager : MonoBehaviour
{
    [MenuItem("Tools/Fix GameManager Prefabs")]
    public static void Fix()
    {
        GameManager gm = Object.FindFirstObjectByType<GameManager>();
        if (gm != null)
        {
            GameObject nibiru = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabricado/Nibiru.prefab");
            GameObject enemy = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabricado/enemy.prefab");
            GameObject powerup = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabricado/PowerUp.prefab");
            
            gm.asteroid = nibiru;
            gm.enemy = enemy;
            gm.powerup = powerup;
            
            EditorUtility.SetDirty(gm);
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(gm.gameObject.scene);
            Debug.Log("GameManager prefabs successfully fixed!");
        }
        else
        {
            Debug.LogError("GameManager not found in scene!");
        }
    }
}
