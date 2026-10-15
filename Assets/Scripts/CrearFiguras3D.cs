
using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class CrearFiguras3D : MonoBehaviour
{
    public enum TipoFigura3D
    {
        Cono,
        Piramide
    }

    [Header("Figura geométrica")]
    [SerializeField] private TipoFigura3D tipoFigura = TipoFigura3D.Cono;

    [Header("Dimensiones")]
    [SerializeField] private float radio = 1.2f;
    [SerializeField] private float altura = 2.5f;
    [SerializeField] private int segmentos = 64;

    private void Start()
    {
        GenerarFigura();
    }

    private void GenerarFigura()
    {
        Mesh mesh;

        switch (tipoFigura)
        {
            case TipoFigura3D.Cono:
                mesh = CrearCono();
                break;

            case TipoFigura3D.Piramide:
                mesh = CrearPiramide();
                break;

            default:
                return;
        }

        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        GetComponent<MeshFilter>().mesh = mesh;
    }

    private Mesh CrearCono()
    {
        int cantidad = Mathf.Max(3, segmentos);
        float mitadAltura = altura / 2f;

        Vector3[] vertices = new Vector3[cantidad * 2 + 2];
        int[] triangulos = new int[cantidad * 6];

        int centroBase = cantidad * 2;
        int punta = centroBase + 1;

        for (int i = 0; i < cantidad; i++)
        {
            float angulo = i * Mathf.PI * 2f / cantidad;

            float x = Mathf.Cos(angulo) * radio;
            float z = Mathf.Sin(angulo) * radio;

            vertices[i] = new Vector3(x, -mitadAltura, z);
            vertices[i + cantidad] = new Vector3(x, -mitadAltura, z);
        }

        vertices[centroBase] = new Vector3(0f, -mitadAltura, 0f);
        vertices[punta] = new Vector3(0f, mitadAltura, 0f);

        int t = 0;

        for (int i = 0; i < cantidad; i++)
        {
            int siguiente = (i + 1) % cantidad;

            // Superficie lateral
            triangulos[t++] = i;
            triangulos[t++] = punta;
            triangulos[t++] = siguiente;

            // Base circular cerrada, orientada hacia abajo
            triangulos[t++] = centroBase;
            triangulos[t++] = i + cantidad;
            triangulos[t++] = siguiente + cantidad;
        }

        Mesh mesh = new Mesh();
        mesh.name = "MallaCono";

        mesh.vertices = vertices;
        mesh.triangles = triangulos;

        return mesh;
    }


    private Mesh CrearPiramide()
    {
        float b = radio;
        float h = altura / 2f;

        Vector3 A = new Vector3(-b, -h, -b);
        Vector3 B = new Vector3(b, -h, -b);
        Vector3 C = new Vector3(b, -h, b);
        Vector3 D = new Vector3(-b, -h, b);
        Vector3 P = new Vector3(0f, h, 0f);

        // Cada cara tiene sus propios vértices
        // para mantener las aristas definidas.
        Vector3[] vertices =
        {
        // Cara frontal
        D, C, P,

        // Cara derecha
        C, B, P,

        // Cara trasera
        B, A, P,

        // Cara izquierda
        A, D, P,

        // Base cuadrada
        A, B, C,
        A, C, D
    };

        int[] triangulos = new int[vertices.Length];

        for (int i = 0; i < triangulos.Length; i++)
        {
            triangulos[i] = i;
        }

        Mesh mesh = new Mesh();
        mesh.name = "MallaPiramide";
        mesh.vertices = vertices;
        mesh.triangles = triangulos;

        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        return mesh;
    }

}
