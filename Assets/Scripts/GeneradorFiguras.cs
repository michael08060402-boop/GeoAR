
using System.Collections.Generic;
using UnityEngine;

public class GeneradorFiguras : MonoBehaviour
{
    [Header("Figuras de Primaria")]
    [SerializeField] private GameObject[] figurasPrimaria;

    [Header("Punto de aparición")]
    [SerializeField] private Transform puntoGeneracion;

    private readonly List<GameObject> figurasCreadas = new List<GameObject>();

    public void CrearFigura(int indice)
    {
        if (indice < 0 || indice >= figurasPrimaria.Length)
        {
            Debug.LogWarning("Índice no válido.");
            return;
        }

        GameObject prefab = figurasPrimaria[indice];

        if (prefab == null)
        {
            Debug.LogWarning("Prefab no asignado.");
            return;
        }

        Vector3 posicion = puntoGeneracion != null
            ? puntoGeneracion.position
            : transform.position;

        GameObject nuevaFigura = Instantiate(
            prefab,
            posicion,
            Quaternion.identity
        );

        figurasCreadas.Add(nuevaFigura);

        AudioManager.Instance?.ReproducirBurbuja();
    }

    public void LimpiarTodo()
    {
        foreach (GameObject figura in figurasCreadas)
        {
            if (figura != null)
            {
                Destroy(figura);
            }
        }

        figurasCreadas.Clear();
    }
}
