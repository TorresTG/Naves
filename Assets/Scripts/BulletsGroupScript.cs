using UnityEngine;

public class BulletsGroupScript : MonoBehaviour
{
    void Start()
    {
        // Desacoplar todos los proyectiles hijos para que se muevan libremente y se destruyan solos
        transform.DetachChildren();
        // Destruir el contenedor vacío
        Destroy(gameObject);
    }
}
