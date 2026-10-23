
using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class CrearFiguras2D : MonoBehaviour
{
    public enum TipoFigura
    {
        Circulo,
        Cuadrado,
        Triangulo,
        Rectangulo,
        Ovalo,
        Rombo
    }

    [Header("Figura geometrica")]
    [SerializeField] private TipoFigura tipoFigura = TipoFigura.Circulo;

    [Header("Dimensiones")]
    [SerializeField] private float grosor = 0.08f;
    [SerializeField] private float radio = 1.5f;
    [SerializeField] private int segmentos = 64;

    private void Start()
    {
        GenerarFigura();

        MeshCollider colliderFigura = GetComponent<MeshCollider>();

        if (colliderFigura != null)
        {
            colliderFigura.sharedMesh = null;
            colliderFigura.sharedMesh = GetComponent<MeshFilter>().mesh;
        }
    }

    private void GenerarFigura()
    {
        Vector2[] puntos;

        switch (tipoFigura)
        {
            case TipoFigura.Circulo:
                puntos = CrearElipse(radio, radio);
                break;

            case TipoFigura.Cuadrado:
                puntos = new Vector2[]
                {
                    new Vector2(-1.5f, -1.5f),
                    new Vector2(1.5f, -1.5f),
                    new Vector2(1.5f, 1.5f),
                    new Vector2(-1.5f, 1.5f)
                };
                break;

            case TipoFigura.Triangulo:
                float altura = Mathf.Sqrt(3f) * 1.5f;

                puntos = new Vector2[]
                {
                    new Vector2(-1.5f, -altura / 3f),
                    new Vector2(1.5f, -altura / 3f),
                    new Vector2(0f, altura * 2f / 3f)
                };
                break;

            case TipoFigura.Rectangulo:
                puntos = new Vector2[]
                {
                    new Vector2(-1.7f, -1.1f),
                    new Vector2(1.7f, -1.1f),
                    new Vector2(1.7f, 1.1f),
                    new Vector2(-1.7f, 1.1f)
                };
                break;

            case TipoFigura.Ovalo:
                puntos = CrearElipse(1.7f, 1.1f);
                break;

            case TipoFigura.Rombo:
                puntos = new Vector2[]
                {
                    new Vector2(0f, -1.7f),
                    new Vector2(1.2f, 0f),
                    new Vector2(0f, 1.7f),
                    new Vector2(-1.2f, 0f)
                };
                break;

            default:
                return;
        }

        CrearMalla(puntos);
    }

    private Vector2[] CrearElipse(float radioX, float radioY)
    {
        int cantidad = Mathf.Max(3, segmentos);
        Vector2[] puntos = new Vector2[cantidad];

        for (int i = 0; i < cantidad; i++)
        {
            float angulo = i * Mathf.PI * 2f / cantidad;

            puntos[i] = new Vector2(
                Mathf.Cos(angulo) * radioX,
                Mathf.Sin(angulo) * radioY
            );
        }

        return puntos;
    }

    private void CrearMalla(Vector2[] puntos)
    {
        int cantidad = puntos.Length;
        float mitad = Mathf.Max(0.001f, grosor) / 2f;

        Vector3[] vertices = new Vector3[cantidad * 2 + 2];

        for (int i = 0; i < cantidad; i++)
        {
            vertices[i] = new Vector3(
                puntos[i].x,
                puntos[i].y,
                -mitad
            );

            vertices[i + cantidad] = new Vector3(
                puntos[i].x,
                puntos[i].y,
                mitad
            );
        }

        int centroFrontal = cantidad * 2;
        int centroTrasero = centroFrontal + 1;

        vertices[centroFrontal] = new Vector3(0f, 0f, -mitad);
        vertices[centroTrasero] = new Vector3(0f, 0f, mitad);

        int[] triangulos = new int[cantidad * 12];
        int t = 0;

        for (int i = 0; i < cantidad; i++)
        {
            int siguiente = (i + 1) % cantidad;

            // Cara frontal
            triangulos[t++] = centroFrontal;
            triangulos[t++] = siguiente;
            triangulos[t++] = i;

            // Cara posterior
            triangulos[t++] = centroTrasero;
            triangulos[t++] = i + cantidad;
            triangulos[t++] = siguiente + cantidad;

            // Primer triangulo lateral
            triangulos[t++] = i;
            triangulos[t++] = siguiente;
            triangulos[t++] = siguiente + cantidad;

            // Segundo triangulo lateral
            triangulos[t++] = i;
            triangulos[t++] = siguiente + cantidad;
            triangulos[t++] = i + cantidad;
        }

        Mesh mesh = new Mesh();
        mesh.name = "Malla_" + tipoFigura;

        mesh.vertices = vertices;
        mesh.triangles = triangulos;

        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        GetComponent<MeshFilter>().mesh = mesh;
    }
}
