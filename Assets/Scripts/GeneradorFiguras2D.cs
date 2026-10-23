
using System.Collections.Generic;
using UnityEngine;

public class GeneradorFiguras2D : MonoBehaviour
{
    [Header("Figuras de Inicial")]
    [SerializeField] private GameObject[] figuras2D;

    [Header("Espacio de dibujo")]
    [SerializeField] private Transform espacioDibujo2D;

    [Header("Orden de capas")]
    [SerializeField] private float separacionCapas = 0.01f;

    private readonly List<GameObject> figurasCreadas = new List<GameObject>();

    private int siguienteCapa = 0;

    public void CrearFigura(int indice)
    {
        if (indice < 0 || indice >= figuras2D.Length)
            return;

        if (figuras2D[indice] == null || espacioDibujo2D == null)
            return;

        GameObject figura = Instantiate(
            figuras2D[indice],
            espacioDibujo2D
        );

        // Cada figura nueva queda mas cerca de la camara
        float profundidad = -siguienteCapa * separacionCapas;

        figura.transform.localPosition = new Vector3(
            0f, 0f, profundidad
        );

        figura.transform.localRotation = Quaternion.identity;
        figura.SetActive(true);

        figurasCreadas.Add(figura);
        siguienteCapa++;

        AudioManager.Instance?.ReproducirBurbuja();
    }

    public void TraerAlFrente(GameObject figura)
    {
        if (figura == null || !figurasCreadas.Contains(figura))
            return;

        float profundidad = -siguienteCapa * separacionCapas;

        Vector3 posicion = figura.transform.localPosition;
        posicion.z = profundidad;

        figura.transform.localPosition = posicion;
        siguienteCapa++;
    }


    public void DeshacerUltimaFigura()
    {
        if (figurasCreadas.Count == 0)
            return;

        int ultimoIndice = figurasCreadas.Count - 1;

        GameObject ultimaFigura = figurasCreadas[ultimoIndice];

        figurasCreadas.RemoveAt(ultimoIndice);

        if (ultimaFigura != null)
            Destroy(ultimaFigura);
    }

    public void LimpiarTodo()
    {
        foreach (GameObject figura in figurasCreadas)
        {
            if (figura != null)
                Destroy(figura);
        }

        figurasCreadas.Clear();
        siguienteCapa = 0;
    }
}
