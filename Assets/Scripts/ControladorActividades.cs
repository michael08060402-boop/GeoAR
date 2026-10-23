
using UnityEngine;
using TMPro;

public class ControladorActividades : MonoBehaviour
{
    [Header("Texto de instrucciones")]
    [SerializeField] private TMP_Text textoInstruccion;

    [Header("Audios de las actividades")]
    [SerializeField] private AudioClip[] voces;

    private readonly string[] instruccionesInicial =
    {
        "¡Vamos a construir una casa!",
        "¡Vamos a construir un árbol!",
        "¡Vamos a construir un cohete!",
        "¡Vamos a crear libremente!"
    };

    private readonly string[] instruccionesPrimaria =
    {
        "¡Vamos a construir una torre!",
        "¡Vamos a construir un robot!",
        "¡Vamos a construir un castillo!",
        "¡Vamos a crear libremente!"
    };

    [Header("Nivel")]
    [SerializeField] private bool esPrimaria = false;

    private int actividadActual = 0;

    private void Start()
    {
        MostrarActividad();
    }

    public void SiguienteActividad()
    {
        actividadActual = (actividadActual + 1) % 4;
        MostrarActividad();
    }

    private void MostrarActividad()
    {
        string[] instrucciones = esPrimaria
            ? instruccionesPrimaria
            : instruccionesInicial;

        if (textoInstruccion != null)
            textoInstruccion.text = instrucciones[actividadActual];

        if (voces != null &&
            actividadActual < voces.    Length &&
            voces[actividadActual] != null)
        {
            AudioManager.Instance?.ReproducirVoz(voces[actividadActual]);
        }
    }
}
