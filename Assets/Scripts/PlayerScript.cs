using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerScript : MonoBehaviour
{
    public GameObject bullet;
    public GameObject bullets; // prefab for multiple shot
    
    [SerializeField] private float moveSpeed = 5f;
    
    public int vidas = 5;
    public int tipo_disparo = 1; // 1 = normal, 2 = multiple

    public SoundScript soundScript;
    
    private Rigidbody2D _rb;
    private Vector2 _moveInput;

    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        // Punto 4: Inicializar centrada y mirando hacia arriba
        transform.position = Vector3.zero;
        transform.rotation = Quaternion.identity;
        
        tipo_disparo = 1;
        vidas = 5;
    }

    void Update()
    {
        if (vidas <= 0) return; // No hacer nada si está muerto

        // Punto 4: Rotación hacia el mouse
        Vector3 mouse_pos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector3 direccion = (mouse_pos - transform.position);
        float angle = Mathf.Atan2(direccion.y, direccion.x) * Mathf.Rad2Deg - 90;
        transform.rotation = Quaternion.Euler(0, 0, angle);

        // Punto 4: Traslación con WASD y Flechas unificada y sin bugs
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");
        _moveInput = new Vector2(moveX, moveY).normalized;

        // Punto 4 y 5: Disparo (Normal y Múltiple)
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            soundScript.PlayAudioDisparo();

            if (tipo_disparo == 1)
            {
                // Disparo normal
                Instantiate(bullet, transform.position, transform.rotation);
            }
            else if (tipo_disparo == 2)
            {
                // Disparo múltiple
                GameObject b = Instantiate(bullets, transform.position, transform.rotation);
                Destroy(b, 3f);
            }
        }
    }

    void FixedUpdate()
    {
        if (vidas <= 0) return;
        
        // Movimiento por físicas
        _rb.MovePosition(_rb.position + _moveInput * moveSpeed * Time.fixedDeltaTime);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        HandleCollision(collision.gameObject);
    }

    void OnTriggerEnter2D(Collider2D collider)
    {
        HandleCollision(collider.gameObject);
    }

    private void HandleCollision(GameObject obj)
    {
        if (vidas <= 0) return;

        // Punto 5 y 8: PowerUp disparo múltiple
        if (obj.CompareTag("powerup"))
        {
            tipo_disparo = 2; // Activar disparo múltiple
            Destroy(obj);
            return;
        }

        // Punto 5 y 9: Recibir daño de Asteroides, Naves Enemigas o Balas Enemigas
        if (obj.TryGetComponent<NibiruScript>(out _) || 
            obj.TryGetComponent<EnemyScript>(out _) || 
            obj.TryGetComponent<EballScript>(out _))
        {
            vidas--;
            tipo_disparo = 1; // Perder la mejora y volver a normal
            Destroy(obj); // Destruir el obstáculo que nos golpeó

            if (vidas <= 0)
            {
                // Morir y activar Game Over
                var gm = FindFirstObjectByType<GameManager>();
                if (gm != null) gm.MostrarGameOver();
                gameObject.SetActive(false); // Ocultar al jugador
            }
        }
    }
}
