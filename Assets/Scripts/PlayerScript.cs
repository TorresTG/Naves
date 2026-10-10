using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerScript : MonoBehaviour
{
    public GameObject bullet;
    public GameObject bullets; // prefab for multiple shot if assigned
    public GameObject piercingBullet; // Prefab para el disparo alternativo (bala perforante)
    
    [SerializeField] private float moveSpeed = 5f;
    
    public int vidas = 5;
    public int tipo_disparo = 1; // 1 = SNG (normal), 2 = MUL (múltiple), 3 = ALT (alternativo)
    public bool tieneDisparoMultiple = false;
    public bool tieneDisparoAlternativo = false;

    public SoundScript soundScript;
    
    private Rigidbody2D _rb;
    private Collider2D _col;
    private SpriteRenderer _sr;
    private Vector2 _moveInput;
    private bool _invulnerable = false;

    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _col = GetComponent<Collider2D>();
        _sr = GetComponent<SpriteRenderer>();

        if (_rb != null)
        {
            // Cinemático con contactos completos: detecta colisiones/triggers con todo
            // pero no recibe empujes de físicas ni desvíos laterales al disparar
            _rb.bodyType = RigidbodyType2D.Kinematic;
            _rb.useFullKinematicContacts = true;
            _rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            _rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            _rb.linearVelocity = Vector2.zero;
        }
    }

    void Start()
    {
        transform.position = Vector3.zero;
        transform.rotation = Quaternion.identity;
        
        tipo_disparo = 1;
        vidas = 5;
        _invulnerable = false;
        tieneDisparoMultiple = false;
        tieneDisparoAlternativo = false;

#if UNITY_EDITOR
        if (piercingBullet == null)
        {
            piercingBullet = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabricado/piercingBullet.prefab");
        }
#endif
    }

    void Update()
    {
        if (vidas <= 0) return;

        // Rotación orientada hacia el cursor del mouse
        if (Camera.main != null)
        {
            Vector3 mouse_pos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector3 direccion = (mouse_pos - transform.position);
            float angle = Mathf.Atan2(direccion.y, direccion.x) * Mathf.Rad2Deg - 90f;
            transform.rotation = Quaternion.Euler(0, 0, angle);
        }

        // Movimiento con WASD y Flechas
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");
        _moveInput = new Vector2(moveX, moveY).normalized;

        // Asegurar que solo pueda tener seleccionado un disparo desbloqueado
        if (tipo_disparo == 2 && !tieneDisparoMultiple)
        {
            tipo_disparo = 1;
        }
        else if (tipo_disparo == 3 && !tieneDisparoAlternativo)
        {
            tipo_disparo = 1;
        }

        // Cambiar tipo de disparo con la tecla R (únicamente entre los desbloqueados)
        if (Input.GetKeyDown(KeyCode.R))
        {
            CambiarTipoDisparo();
        }

        // Disparo normal, múltiple o alternativo
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            if (soundScript != null) soundScript.PlayAudioDisparo();

            if (tipo_disparo == 2 && tieneDisparoMultiple)
            {
                // Disparo múltiple (3 balas en abanico al frente)
                DispararBala(bullet, Vector3.zero, 0f);
                DispararBala(bullet, transform.right * 0.25f, -12f);
                DispararBala(bullet, -transform.right * 0.25f, 12f);
            }
            else if (tipo_disparo == 3 && tieneDisparoAlternativo)
            {
                // Disparo alternativo (bala perforante que atraviesa hasta 4 objetivos distintos)
                GameObject balaAUsar = piercingBullet != null ? piercingBullet : bullet;
                DispararBala(balaAUsar, Vector3.zero, 0f);
            }
            else
            {
                // Disparo normal (1 bala recta) - Default
                DispararBala(bullet, Vector3.zero, 0f);
            }
        }
    }

    private void DispararBala(GameObject prefabBala, Vector3 offsetLateral, float anguloOffset)
    {
        if (prefabBala == null) prefabBala = bullet;
        if (prefabBala == null) return;

        // Spawnea por delante de la nave con 90 grados de rotación para orientar la punta de la bala hacia adelante
        Vector3 spawnPos = transform.position + (transform.up * 0.6f) + offsetLateral;
        Quaternion spawnRot = transform.rotation * Quaternion.Euler(0, 0, 90f + anguloOffset);

        GameObject b = Instantiate(prefabBala, spawnPos, spawnRot);

        // Ignorar colisiones físicas entre la nave y su propia bala para evitar desvíos
        Collider2D bulletCol = b.GetComponent<Collider2D>();
        if (_col != null && bulletCol != null)
        {
            Physics2D.IgnoreCollision(_col, bulletCol, true);
        }
    }

    public void CambiarTipoDisparo()
    {
        // Alternar cíclicamente únicamente entre los disparos disponibles/desbloqueados:
        // SNG (1) siempre está disponible.
        // MUL (2) solo si tieneDisparoMultiple está desbloqueado.
        // ALT (3) solo si tieneDisparoAlternativo está desbloqueado.
        if (tipo_disparo == 1)
        {
            if (tieneDisparoMultiple)
            {
                tipo_disparo = 2;
            }
            else if (tieneDisparoAlternativo)
            {
                tipo_disparo = 3;
            }
            // Si ninguno especial está desbloqueado, se mantiene en 1 (SNG)
        }
        else if (tipo_disparo == 2)
        {
            if (tieneDisparoAlternativo)
            {
                tipo_disparo = 3;
            }
            else
            {
                tipo_disparo = 1;
            }
        }
        else if (tipo_disparo == 3)
        {
            tipo_disparo = 1; // Siempre vuelve al default SNG
        }
        else
        {
            tipo_disparo = 1;
        }
    }

    public void ActivarPowerUp(int tipo)
    {
        tipo_disparo = tipo;
        if (tipo == 2) tieneDisparoMultiple = true;
        if (tipo == 3) tieneDisparoAlternativo = true;
    }

    void FixedUpdate()
    {
        if (vidas <= 0 || _rb == null) return;

        _rb.linearVelocity = Vector2.zero; // Evitar cualquier fuerza residual
        _rb.MovePosition(_rb.position + _moveInput * moveSpeed * Time.fixedDeltaTime);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        HandleImpact(collision.gameObject);
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        HandleImpact(collision.gameObject);
    }

    void OnTriggerEnter2D(Collider2D collider)
    {
        HandleImpact(collider.gameObject);
    }

    void OnTriggerStay2D(Collider2D collider)
    {
        HandleImpact(collider.gameObject);
    }

    public void CurarVida(int cantidad = 1)
    {
        if (vidas <= 0) return;
        vidas = Mathf.Min(vidas + cantidad, 5); // No puede recuperar más del máximo (5)
    }

    public void HandleImpact(GameObject obj)
    {
        if (obj == null || vidas <= 0) return;

        // 1. Recolección de PowerUp de Vida (Corazón Amarillo)
        PowerUpVidaScript puv = obj.GetComponentInParent<PowerUpVidaScript>();
        if (puv != null || obj.name.ToLower().Contains("corazonamarillo") || obj.name.ToLower().Contains("powerupvida"))
        {
            CurarVida(1);
            GameObject targetToDestroy = obj.transform.root != null ? obj.transform.root.gameObject : obj;
            Destroy(targetToDestroy);
            return;
        }

        // 2. Recolección de PowerUp de Disparo (Disparo múltiple o alternativo)
        powerUpScript pus = obj.GetComponentInParent<powerUpScript>();
        bool isPowerUp = obj.CompareTag("powerup") || 
                         pus != null || 
                         obj.name.ToLower().Contains("powerup");

        if (isPowerUp)
        {
            int tipo = (pus != null) ? pus.tipoPowerUp : 2;
            ActivarPowerUp(tipo);
            GameObject targetToDestroy = obj.transform.root != null ? obj.transform.root.gameObject : obj;
            Destroy(targetToDestroy);
            return;
        }

        // 2. Colisión con obstáculos (Nave enemiga, Asteroide o Disparo enemigo)
        bool isObstacle = obj.GetComponentInParent<NibiruScript>() != null || 
                          obj.GetComponentInParent<EnemyScript>() != null || 
                          obj.GetComponentInParent<Enemy2Script>() != null || 
                          obj.GetComponentInParent<EballScript>() != null || 
                          obj.CompareTag("eball") ||
                          obj.name.ToLower().Contains("nibiru") || 
                          obj.name.ToLower().Contains("enemy") || 
                          obj.name.ToLower().Contains("eball");

        if (isObstacle)
        {
            GameObject obstacleToDestroy = (obj.transform.root != null && obj.transform.root != transform) 
                                            ? obj.transform.root.gameObject 
                                            : obj;
            RecibirDanio(obstacleToDestroy);
        }
    }

    public void RecibirDanio(GameObject origenDanio)
    {
        if (_invulnerable || vidas <= 0) return;

        vidas--;

        // Con el poder equipado la nave recibe daño:
        // se perderá el powerup que esté equipado pero se mantendrá el otro disparo que no se esté usando.
        // El disparo SNG es el default y no se puede quitar.
        if (tipo_disparo == 2)
        {
            tieneDisparoMultiple = false; // Se pierde el poder equipado
            tipo_disparo = 1;             // Vuelve al disparo normal por defecto (SNG)
        }
        else if (tipo_disparo == 3)
        {
            tieneDisparoAlternativo = false; // Se pierde el poder equipado
            tipo_disparo = 1;                // Vuelve al disparo normal por defecto (SNG)
        }
        // Si tipo_disparo == 1 (SNG), es el disparo default y no se quita;
        // cualquier otro poder no usado se mantiene en reserva.

        if (origenDanio != null && origenDanio != gameObject)
        {
            Destroy(origenDanio); // El objeto que colisionó con la nave se destruye
        }

        if (soundScript != null) soundScript.PlayAudioExplosion();

        if (vidas <= 0)
        {
            var gm = Object.FindAnyObjectByType<GameManager>();
            if (gm != null) gm.MostrarGameOver();
            gameObject.SetActive(false);
        }
        else
        {
            StartCoroutine(InvulnerabilityRoutine());
        }
    }

    private IEnumerator InvulnerabilityRoutine()
    {
        _invulnerable = true;
        if (_sr != null)
        {
            for (int i = 0; i < 4; i++)
            {
                _sr.color = new Color(1f, 1f, 1f, 0.3f);
                yield return new WaitForSeconds(0.1f);
                _sr.color = new Color(1f, 1f, 1f, 1f);
                yield return new WaitForSeconds(0.1f);
            }
        }
        else
        {
            yield return new WaitForSeconds(0.8f);
        }
        _invulnerable = false;
    }
}
