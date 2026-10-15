
using UnityEngine;
using UnityEngine.EventSystems;

public class ControlFiguraInteractiva : MonoBehaviour
{
    [Header("Rotación")]
    [SerializeField] private float velocidadRotacion = 0.3f;

    [Header("Zoom")]
    [SerializeField] private float velocidadZoom = 0.01f;
    [SerializeField] private float escalaMinima = 0.6f;
    [SerializeField] private float escalaMaxima = 2f;

    [Header("Movimiento")]
    [SerializeField] private float velocidadMovimiento = 0.005f;
    [SerializeField] private float limiteMovimiento = 2f;

    private Vector2 posicionAnterior;
    private float distanciaAnterior;
    private Vector2 centroAnterior;
    private bool interactuando;
    private Vector3 escalaOriginal;

    private void Start()
    {
        // Guardar las proporciones originales de la figura
        escalaOriginal = transform.localScale;
    }

    private void Update()
    {
        if (Input.touchCount >= 2)
        {
            ControlarDosDedos();
        }
        else if (Input.touchCount == 1)
        {
            ControlarUnDedo();
        }
        else
        {
            ControlarMouse();
        }
    }

    private void ControlarUnDedo()
    {
        Touch toque = Input.GetTouch(0);

        if (toque.phase == TouchPhase.Began)
        {
            interactuando = !EstaSobreUI(toque.fingerId);
            posicionAnterior = toque.position;
        }

        if (toque.phase == TouchPhase.Moved && interactuando)
        {
            Vector2 diferencia = toque.position - posicionAnterior;
            Girar(diferencia);
            posicionAnterior = toque.position;
        }

        if (toque.phase == TouchPhase.Ended ||
            toque.phase == TouchPhase.Canceled)
        {
            interactuando = false;
        }
    }

    private void ControlarDosDedos()
    {
        Touch toque1 = Input.GetTouch(0);
        Touch toque2 = Input.GetTouch(1);

        Vector2 centroActual =
            (toque1.position + toque2.position) / 2f;

        float distanciaActual =
            Vector2.Distance(toque1.position, toque2.position);

        if (toque1.phase == TouchPhase.Began ||
            toque2.phase == TouchPhase.Began)
        {
            interactuando = !EstaSobreUI(toque1.fingerId) &&
                            !EstaSobreUI(toque2.fingerId);
            distanciaAnterior = distanciaActual;
            centroAnterior = centroActual;
            return;
        }

        if (!interactuando)
            return;

        float diferenciaZoom = distanciaActual - distanciaAnterior;
        AplicarZoom(diferenciaZoom * velocidadZoom);

        Vector2 diferenciaMovimiento = centroActual - centroAnterior;
        Mover(diferenciaMovimiento);

        distanciaAnterior = distanciaActual;
        centroAnterior = centroActual;
    }

    private void ControlarMouse()
    {
        if (Input.GetMouseButtonDown(0) ||
            Input.GetMouseButtonDown(1))
        {
            interactuando = !EstaSobreUI();
            posicionAnterior = Input.mousePosition;
        }

        if (Input.GetMouseButtonUp(0) ||
            Input.GetMouseButtonUp(1))
        {
            interactuando = false;
        }

        if (interactuando)
        {
            Vector2 posicionActual = Input.mousePosition;
            Vector2 diferencia = posicionActual - posicionAnterior;

            if (Input.GetMouseButton(0))
                Girar(diferencia);

            if (Input.GetMouseButton(1))
                Mover(diferencia);

            posicionAnterior = posicionActual;
        }

        if (!EstaSobreUI())
        {
            float rueda = Input.mouseScrollDelta.y;

            if (Mathf.Abs(rueda) > 0.01f)
                AplicarZoom(rueda * 0.1f);
        }
    }

    private void Girar(Vector2 diferencia)
    {
        transform.Rotate(
            Vector3.up,
            -diferencia.x * velocidadRotacion,
            Space.World
        );

        transform.Rotate(
            Vector3.right,
            diferencia.y * velocidadRotacion,
            Space.World
        );
    }

    private void AplicarZoom(float cantidad)
    {
        float escalaActual = transform.localScale.x / escalaOriginal.x;

        float nuevaEscala = Mathf.Clamp(
            escalaActual + cantidad,
            escalaMinima,
            escalaMaxima
        );

        transform.localScale = escalaOriginal * nuevaEscala;
    }

    private void Mover(Vector2 diferencia)
    {
        Vector3 movimiento = new Vector3(
            diferencia.x,
            diferencia.y,
            0f
        ) * velocidadMovimiento;

        Vector3 nuevaPosicion = transform.localPosition + movimiento;

        nuevaPosicion.x = Mathf.Clamp(
            nuevaPosicion.x, -limiteMovimiento, limiteMovimiento
        );

        nuevaPosicion.y = Mathf.Clamp(
            nuevaPosicion.y, -limiteMovimiento, limiteMovimiento
        );

        transform.localPosition = nuevaPosicion;
    }

    private bool EstaSobreUI(int dedo = -1)
    {
        if (EventSystem.current == null)
            return false;

        return dedo >= 0
            ? EventSystem.current.IsPointerOverGameObject(dedo)
            : EventSystem.current.IsPointerOverGameObject();
    }
}
