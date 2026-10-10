using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class VidasScript : MonoBehaviour
{
    public Sprite corazonSprite;
    public PlayerScript player;
    public List<Image> corazones = new List<Image>();

    [Header("Indicador Tipo Disparo")]
    public TextMeshProUGUI textoTipoDisparo;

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

        CrearIndicadorDisparoSiFalta();
        ActualizarCorazones();
        ActualizarIndicadorDisparo();
    }

    void Update()
    {
        ActualizarCorazones();
        ActualizarIndicadorDisparo();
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
        // Limpiar unicamente elementos hijos de corazones para no borrar el indicador
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Transform child = transform.GetChild(i);
            if (child.name.StartsWith("Corazon_"))
            {
                Destroy(child.gameObject);
            }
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

    public void CrearIndicadorDisparoSiFalta()
    {
        if (textoTipoDisparo == null)
        {
            Transform child = transform.Find("TextoTipoDisparo");
            if (child != null)
            {
                textoTipoDisparo = child.GetComponent<TextMeshProUGUI>();
            }
        }

        if (textoTipoDisparo == null)
        {
            GameObject textoGO = new GameObject("TextoTipoDisparo", typeof(RectTransform), typeof(TextMeshProUGUI));
            textoGO.transform.SetParent(transform, false);

            RectTransform rt = textoGO.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(1f, 0.5f); // Alineado a la derecha, pegado a la izquierda del primer corazón
            rt.sizeDelta = new Vector2(65f, 30f);
            rt.anchoredPosition = new Vector2(posicionInicial.x - 14f, posicionInicial.y);

            textoTipoDisparo = textoGO.GetComponent<TextMeshProUGUI>();
            textoTipoDisparo.fontSize = 20;
            textoTipoDisparo.fontStyle = FontStyles.Bold;
            textoTipoDisparo.alignment = TextAlignmentOptions.Right;
        }

        ActualizarIndicadorDisparo();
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
                corazones[i].gameObject.SetActive(i < vidasActuales);
            }
        }
    }

    public void ActualizarIndicadorDisparo()
    {
        if (player == null)
        {
            player = Object.FindAnyObjectByType<PlayerScript>();
        }

        if (textoTipoDisparo == null) return;

        int tipo = (player != null) ? player.tipo_disparo : 1;

        switch (tipo)
        {
            case 1:
                // Disparo normal: siglas SNG en blanco
                textoTipoDisparo.text = "SNG";
                textoTipoDisparo.color = Color.white;
                break;
            case 2:
                // Disparo múltiple: siglas MUL en rojo
                textoTipoDisparo.text = "MUL";
                textoTipoDisparo.color = Color.red;
                break;
            case 3:
                // Disparo alternativo: siglas ALT en azul claro
                textoTipoDisparo.text = "ALT";
                textoTipoDisparo.color = new Color(0.2f, 0.8f, 1f, 1f); // Azul claro / celeste
                break;
            default:
                textoTipoDisparo.text = "SNG";
                textoTipoDisparo.color = Color.white;
                break;
        }
    }
}
