using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ColoresMenuNivel : MonoBehaviour
{
    [Header("Tarjetas del menú")]
    [SerializeField] private Image tarjetaExplorar;
    [SerializeField] private Image tarjetaCrear;
    [SerializeField] private Image tarjetaAprender;

    [Header("Descripciones del menú")]
    [SerializeField] private TMP_Text textoExplorar;
    [SerializeField] private TMP_Text textoCrear;
    [SerializeField] private TMP_Text textoAprender;

    [Header("Colores de Primaria")]
    [SerializeField] private Color colorExplorar = new Color32(22, 143, 232, 255);
    [SerializeField] private Color colorCrear = new Color32(19, 184, 166, 255);
    [SerializeField] private Color colorAprender = new Color32(134, 86, 217, 255);

    private void Start()
    {
        if (NavegacionEscenas.NivelSeleccionado == "Primaria")
        {
            // Cambiar colores
            if (tarjetaExplorar != null)
                tarjetaExplorar.color = colorExplorar;

            if (tarjetaCrear != null)
                tarjetaCrear.color = colorCrear;

            if (tarjetaAprender != null)
                tarjetaAprender.color = colorAprender;

            // Descripciones de Primaria
            if (textoExplorar != null)
                textoExplorar.text = "Descubre cuerpos geométricos en 3D";

            if (textoCrear != null)
                textoCrear.text = "Construye y experimenta en 3D";

            if (textoAprender != null)
                textoAprender.text = "Conoce los cuerpos geométricos";
        }
        else
        {
            // Descripciones de Inicial
            if (textoExplorar != null)
                textoExplorar.text = "Descubre figuras en el mundo real";

            if (textoCrear != null)
                textoCrear.text = "Combina formas y crea dibujos";

            if (textoAprender != null)
                textoAprender.text = "Conoce las figuras y sus nombres";
        }
    }
}