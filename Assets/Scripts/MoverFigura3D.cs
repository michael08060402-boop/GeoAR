
using UnityEngine;
using UnityEngine.EventSystems;

public class MoverFigura3D : MonoBehaviour
{
    private Camera camara;
    private CamaraOrbital3D camaraOrbital;
    private Rigidbody cuerpo;

    private bool arrastrando = false;
    private Vector3 posicionObjetivo;
    private float altura;
    private float posicionAnteriorY;

    // Modo compartido por todas las figuras
    private static bool modoAltura = false;

    [Header("Limites de construccion")]
    public Vector2 limitesX = new Vector2(-5f, 5f);
    public Vector2 limitesY = new Vector2(0.5f, 6f);
    public Vector2 limitesZ = new Vector2(-5f, 8f);

    [Header("Movimiento vertical")]
    public float sensibilidadAltura = 0.01f;

    void Awake()
    {
        camara = Camera.main;
        cuerpo = GetComponent<Rigidbody>();

        if (camara != null)
            camaraOrbital = camara.GetComponent<CamaraOrbital3D>();

        if (cuerpo != null)
        {
            cuerpo.useGravity = false;
            cuerpo.isKinematic = true;
            posicionObjetivo = cuerpo.position;
        }
        else
        {
            posicionObjetivo = transform.position;
        }
    }

    void Update()
    {
        // No mover figuras mientras se usa la camara
        if (camaraOrbital != null && camaraOrbital.EstaEnModoCamara())
        {
            arrastrando = false;
            return;
        }

        if (camara == null)
            return;

        // Seleccionar figura
        if (Input.GetMouseButtonDown(0))
        {
            if (EventSystem.current != null &&
                EventSystem.current.IsPointerOverGameObject())
                return;

            Ray rayo = camara.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(rayo, out RaycastHit impacto) &&
                impacto.transform == transform)
            {
                arrastrando = true;

                altura = transform.position.y;
                posicionObjetivo = transform.position;
                posicionAnteriorY = Input.mousePosition.y;
            }
        }

        // Mover figura seleccionada
        if (Input.GetMouseButton(0) && arrastrando)
        {
            if (modoAltura)
            {
                // Movimiento vertical: eje Y
                float diferenciaY =
                    Input.mousePosition.y - posicionAnteriorY;

                posicionObjetivo.y = Mathf.Clamp(
                    posicionObjetivo.y +
                    diferenciaY * sensibilidadAltura,
                    limitesY.x,
                    limitesY.y
                );

                posicionAnteriorY = Input.mousePosition.y;
            }
            else
            {
                // Movimiento horizontal: ejes X y Z
                Plane plano = new Plane(
                    Vector3.up,
                    new Vector3(0, altura, 0)
                );

                Ray rayo = camara.ScreenPointToRay(Input.mousePosition);

                if (plano.Raycast(rayo, out float distancia))
                {
                    Vector3 nuevaPosicion =
                        rayo.GetPoint(distancia);

                    posicionObjetivo = new Vector3(
                        Mathf.Clamp(
                            nuevaPosicion.x,
                            limitesX.x,
                            limitesX.y
                        ),
                        altura,
                        Mathf.Clamp(
                            nuevaPosicion.z,
                            limitesZ.x,
                            limitesZ.y
                        )
                    );
                }
            }
        }

        // Soltar figura
        if (Input.GetMouseButtonUp(0))
        {
            arrastrando = false;
        }
    }

    void FixedUpdate()
    {
        if (!arrastrando)
            return;

        if (cuerpo != null)
            cuerpo.MovePosition(posicionObjetivo);
        else
            transform.position = posicionObjetivo;
    }

    // Activar o desactivar modo Altura
    public void AlternarModoAltura()
    {
        modoAltura = !modoAltura;
    }

    public bool EstaEnModoAltura()
    {
        return modoAltura;
    }
}
