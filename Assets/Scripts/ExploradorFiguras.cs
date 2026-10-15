
using UnityEngine;
using TMPro;

public class ExploradorFiguras : MonoBehaviour
{
    [Header("Interfaz")]
    [SerializeField] private TMP_Text tituloFigura;

    [Header("Información educativa")]
    [SerializeField] private TMP_Text textoDescripcion;

    [Header("Modelos geométricos de Inicial")]
    [SerializeField] private GameObject[] modelosInicial;

    [Header("Modelos geométricos de Primaria")]
    [SerializeField] private GameObject[] modelosPrimaria;

    // Nombres de las figuras de Inicial
    private readonly string[] figurasInicial =
    {
        "Círculo",
        "Cuadrado",
        "Triángulo",
        "Rectángulo",
        "Óvalo",
        "Rombo"
    };

    // Nombres de las figuras de Primaria
    private readonly string[] figurasPrimaria =
    {
        "Cubo",
        "Esfera",
        "Cilindro",
        "Cono",
        "Pirámide",
        "Prisma rectangular"
    };

    // Descripciones educativas de Inicial
    private readonly string[] descripcionesInicial =
    {
        "¡Hola, soy el círculo!\nSoy una figura redonda, no tengo lados ni esquinas. ¡Puedes encontrarme en ruedas, relojes y monedas!",

        "¡Hola, soy el cuadrado!\nTengo cuatro lados iguales y cuatro esquinas. ¡Puedes encontrarme en algunas ventanas y baldosas!",

        "¡Hola, soy el triángulo!\nTengo tres lados y tres esquinas. ¡Puedes encontrarme en algunas señales de tránsito!",

        "¡Hola, soy el rectángulo!\nTengo cuatro lados y cuatro esquinas. Mis lados opuestos son iguales. ¡Me parezco a una puerta!",

        "¡Hola, soy el óvalo!\nSoy una figura redondeada y alargada, sin esquinas. ¡Me parezco a la forma de algunos huevos!",

        "¡Hola, soy el rombo!\nTengo cuatro lados iguales y cuatro esquinas. ¡Puedes encontrarme en algunos cometas de juguete!"
    };

    // Descripciones educativas de Primaria
    private readonly string[] descripcionesPrimaria =
    {
        "¡Soy el cubo!\nTengo seis caras cuadradas, doce aristas y ocho vértices. ¡Me parezco a un dado!",

        "¡Soy la esfera!\nMi superficie es completamente curva. ¡Me parezco a una pelota!",

        "¡Soy el cilindro!\nTengo dos bases circulares y una superficie lateral curva. ¡Me parezco a una lata!",

        "¡Soy el cono!\nTengo una base circular y una punta llamada vértice. ¡Me parezco a un cono de helado!",

        "¡Soy la pirámide!\nTengo una base y caras triangulares que se unen en una punta.",

        "¡Soy el prisma rectangular!\nTengo seis caras rectangulares. ¡Me parezco a una caja de zapatos!"
    };

    private void Start()
    {
        MostrarFiguraSeleccionada();
    }

    private void MostrarFiguraSeleccionada()
    {
        // Identificar el nivel educativo
        bool esPrimaria =
            NavegacionEscenas.NivelSeleccionado == "Primaria";

        // Obtener la figura seleccionada
        int indice = SelectorFiguras.FiguraSeleccionada;

        // Validar el índice
        if (indice < 0 || indice >= 6)
        {
            Debug.LogError(
                "GeoAR: Figura seleccionada no válida."
            );
            return;
        }

        // Seleccionar nombres y descripciones
        string[] figuras = esPrimaria
            ? figurasPrimaria
            : figurasInicial;

        string[] descripciones = esPrimaria
            ? descripcionesPrimaria
            : descripcionesInicial;

        // Actualizar el título
        if (tituloFigura != null)
        {
            tituloFigura.text = figuras[indice];
        }
        else
        {
            Debug.LogError(
                "GeoAR: Falta asignar TituloFigura."
            );
        }

        // Actualizar la descripción educativa
        if (textoDescripcion != null)
        {
            textoDescripcion.text = descripciones[indice];
        }
        else
        {
            Debug.LogError(
                "GeoAR: Falta asignar TextoDescripcion."
            );
        }

        // Mostrar únicamente el modelo de Inicial seleccionado
        for (int i = 0; i < modelosInicial.Length; i++)
        {
            if (modelosInicial[i] != null)
            {
                modelosInicial[i].SetActive(
                    !esPrimaria && i == indice
                );
            }
        }

        // Mostrar únicamente el modelo de Primaria seleccionado
        for (int i = 0; i < modelosPrimaria.Length; i++)
        {
            if (modelosPrimaria[i] != null)
            {
                modelosPrimaria[i].SetActive(
                    esPrimaria && i == indice
                );
            }
        }
    }
}
