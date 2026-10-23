
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SelectorFiguras : MonoBehaviour
{
    public static int FiguraSeleccionada = 0;
    [Header("Textos de las seis tarjetas")]
    [SerializeField] private TMP_Text[] textosFiguras;

    [Header("Imágenes de las seis tarjetas")]
    [SerializeField] private Image[] imagenesFiguras;

    [Header("Sprites de Inicial")]
    [SerializeField] private Sprite[] spritesInicial;

    [Header("Sprites de Primaria")]
    [SerializeField] private Sprite[] spritesPrimaria;

    private readonly string[] figurasInicial =
    {
        "Círculo", "Cuadrado", "Triángulo",
        "Rectángulo", "Óvalo", "Rombo"
    };

    private readonly string[] figurasPrimaria =
    {
        "Cubo", "Esfera", "Cilindro",
        "Cono", "Pirámide", "Prisma rectangular"
    };

    private void Start()
    {
        MostrarFigurasSegunNivel();
    }

    private void MostrarFigurasSegunNivel()
    {
        bool esPrimaria = NavegacionEscenas.NivelSeleccionado == "Primaria";

        string[] nombres = esPrimaria ? figurasPrimaria : figurasInicial;
        Sprite[] sprites = esPrimaria ? spritesPrimaria : spritesInicial;

        if (textosFiguras.Length != 6 ||
            imagenesFiguras.Length != 6 ||
            sprites.Length != 6)
        {
            Debug.LogError("GeoAR: Debes configurar seis textos, imágenes y sprites.");
            return;
        }

        for (int i = 0; i < 6; i++)
        {
            if (textosFiguras[i] == null ||
                imagenesFiguras[i] == null ||
                sprites[i] == null)
            {
                Debug.LogError($"GeoAR: Falta configurar la tarjeta {i + 1}.");
                continue;
            }

            textosFiguras[i].text = nombres[i];
            imagenesFiguras[i].sprite = sprites[i];
        }
    }

    public void SeleccionarFigura(int indice)
    {
        if (indice < 0 || indice >= 6)
        {
            Debug.LogError("GeoAR: Índice de figura no válido.");
            return;
        }

        FiguraSeleccionada = indice;

        Debug.Log("Figura seleccionada: " + indice);

        // Reproducir sonido al seleccionar una figura
        AudioManager.Instance?.ReproducirBurbuja();

        UnityEngine.SceneManagement.SceneManager.LoadScene("ExplorarFigura");
    }

}
