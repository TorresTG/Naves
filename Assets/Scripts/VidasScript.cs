using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class VidasScript : MonoBehaviour
{
    public Sprite corazonSprite;
    public PlayerScript player;
    public List<Image> corazones = new List<Image>();

    [SerializeField] private float tamanoAncho = 26f;
    [SerializeField] private float tamanoAlto = 24f;
    [SerializeField] private float espaciado = 32f;
    [SerializeField] private Vector2 posicionInicial = new Vector2(-330f, 130f);

    void Awake()
    {
        BuscarSpriteSiFalta();
    }

    void Start()
    {
        if (player == null)
        {
            player = Object.FindAnyObjectByType<PlayerScript>();
        }

        BuscarSpriteSiFalta();

        if (corazones == null || corazones.Count == 0)
        {
            CrearIconosCorazon();
        }

        ActualizarCorazones();
    }

    void Update()
    {
        ActualizarCorazones();
    }

    private void BuscarSpriteSiFalta()
    {
        if (corazonSprite == null)
        {
            Sprite[] todosSprites = Resources.FindObjectsOfTypeAll<Sprite>();
            foreach (var s in todosSprites)
            {
                if (s.name.ToLower().Contains("imagencorazon") || s.name.ToLower().Contains("corazon"))
                {
                    corazonSprite = s;
                    break;
                }
            }
        }
    }

    public void CrearIconosCorazon()
    {
        // Limpiar elementos hijos previos
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Destroy(transform.GetChild(i).gameObject);
        }
        corazones.Clear();

        BuscarSpriteSiFalta();

        // Crear 5 iconos de corazon con tamano compacto
        for (int i = 0; i < 5; i++)
        {
            GameObject corazonGO = new GameObject("Corazon_" + (i + 1), typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            corazonGO.transform.SetParent(transform, false);

            RectTransform rt = corazonGO.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(tamanoAncho, tamanoAlto);
            rt.anchoredPosition = new Vector2(posicionInicial.x + (i * espaciado), posicionInicial.y);

            Image img = corazonGO.GetComponent<Image>();
            img.sprite = corazonSprite;
            img.preserveAspect = true;

            corazones.Add(img);
        }
    }

    public void ActualizarCorazones()
    {
        if (player == null)
        {
            player = Object.FindAnyObjectByType<PlayerScript>();
        }

        int vidasActuales = (player != null) ? Mathf.Clamp(player.vidas, 0, 5) : 0;

        for (int i = 0; i < corazones.Count; i++)
        {
            if (corazones[i] != null)
            {
                // Muestra unicamente la cantidad de corazones segun las vidas restantes
                corazones[i].gameObject.SetActive(i < vidasActuales);
            }
        }
    }
}
