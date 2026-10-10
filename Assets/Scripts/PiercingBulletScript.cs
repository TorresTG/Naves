using System.Collections.Generic;
using UnityEngine;

public class PiercingBulletScript : MonoBehaviour
{
    [SerializeField] private float speed = 8f;
    [SerializeField] private int maxImpactos = 4;

    private int impactosActuales = 0;
    private readonly HashSet<GameObject> objetivosGolpeados = new HashSet<GameObject>();
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            // Se desplaza en la dirección de su punta (transform.right en local)
            rb.linearVelocity = transform.right * speed;
        }
    }

    /// <summary>
    /// Registra el impacto en un objetivo. Devuelve true si es un objetivo nuevo y se debe aplicar daño.
    /// Devuelve false si este objetivo ya fue golpeado anteriormente por esta misma bala.
    /// </summary>
    public bool RegistrarImpacto(GameObject target)
    {
        if (target == null) return false;

        GameObject rootTarget = target.transform.root != null ? target.transform.root.gameObject : target;

        if (objetivosGolpeados.Contains(rootTarget) || objetivosGolpeados.Contains(target))
        {
            return false; // No puede golpear al mismo objetivo más de una vez
        }

        objetivosGolpeados.Add(rootTarget);
        objetivosGolpeados.Add(target);
        impactosActuales++;

        // La bala se destruye únicamente cuando ha dado a 4 objetivos distintos
        if (impactosActuales >= maxImpactos)
        {
            Destroy(gameObject);
        }

        return true;
    }

    void OnBecameInvisible()
    {
        Destroy(gameObject);
    }
}
