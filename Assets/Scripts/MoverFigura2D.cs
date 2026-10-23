
using UnityEngine;
using UnityEngine.EventSystems;

public class MoverFigura2D : MonoBehaviour
{
    private static MoverFigura2D figuraSeleccionada;

    private Camera camara;
    private bool arrastrando;
    private Vector3 desplazamiento;
    private float distanciaCamara;

    [Header("Limites del escenario")]
    [SerializeField] private float limiteInferior = 0.37f;
    [SerializeField] private float margen = 0.03f;

    [Header("Tamano")]
    [SerializeField] private float escalaMinima = 0.15f;
    [SerializeField] private float escalaMaxima = 0.8f;
    [SerializeField] private float velocidadRueda = 0.1f;

    [Header("Rotacion")]
    [SerializeField] private float velocidadRotacion = 90f;

    private float distanciaAnteriorDedos;
    private float anguloAnteriorDedos;
    private bool gestoActivo;

    private void Start()
    {
        camara = Camera.main;
    }

    private void OnDisable()
    {
        if (figuraSeleccionada == this)
            figuraSeleccionada = null;
    }

    private void Update()
    {
        if (camara == null) return;

        if (Input.touchCount >= 2)
        {
            ProcesarGesto();
            return;
        }

        gestoActivo = false;

        if (Input.touchCount == 1)
        {
            ProcesarToque(Input.GetTouch(0));
        }
        else if (Input.touchCount == 0)
        {
            ProcesarMouse();
        }

        if (figuraSeleccionada != this) return;

        // Controles para probar desde Unity
        if (Input.touchCount == 0)
        {
            float rueda = Input.mouseScrollDelta.y;

            if (Mathf.Abs(rueda) > 0.01f)
                CambiarEscala(1f + rueda * velocidadRueda);

            float giro = 0f;

            if (Input.GetKey(KeyCode.Q))
                giro += velocidadRotacion * Time.deltaTime;

            if (Input.GetKey(KeyCode.E))
                giro -= velocidadRotacion * Time.deltaTime;

            transform.Rotate(0f, 0f, giro, Space.Self);
        }
    }

    private bool SobreInterfaz(Vector2 posicion)
    {
        if (EventSystem.current == null) return false;

        PointerEventData datos = new PointerEventData(EventSystem.current);
        datos.position = posicion;

        var resultados = new System.Collections.Generic.List<RaycastResult>();
        EventSystem.current.RaycastAll(datos, resultados);

        return resultados.Count > 0;
    }

    private bool TocarEstaFigura(Vector2 posicion)
    {
        if (SobreInterfaz(posicion)) return false;

        Ray rayo = camara.ScreenPointToRay(posicion);

        if (Physics.Raycast(rayo, out RaycastHit impacto))
            return impacto.transform == transform;

        return false;
    }

    private void Seleccionar(Vector2 posicion)
    {
        figuraSeleccionada = this;
        GeneradorFiguras2D generador =
    FindFirstObjectByType<GeneradorFiguras2D>();

        if (generador != null)
        {
            generador.TraerAlFrente(gameObject);
        }
        arrastrando = true;

        distanciaCamara = Vector3.Dot(
            transform.position - camara.transform.position,
            camara.transform.forward
        );

        Vector3 punto = camara.ScreenToWorldPoint(
            new Vector3(posicion.x, posicion.y, distanciaCamara)
        );

        desplazamiento = transform.position - punto;
    }

    private void Mover(Vector2 posicion)
    {
        Vector3 punto = camara.ScreenToWorldPoint(
            new Vector3(posicion.x, posicion.y, distanciaCamara)
        );

        Vector3 nuevaPosicion = punto + desplazamiento;
        Vector3 viewport = camara.WorldToViewportPoint(nuevaPosicion);

        viewport.x = Mathf.Clamp(viewport.x, margen, 1f - margen);
        viewport.y = Mathf.Clamp(viewport.y, limiteInferior, 1f - margen);

        transform.position = camara.ViewportToWorldPoint(viewport);
    }

    private void ProcesarMouse()
    {
        if (Input.GetMouseButtonDown(0) &&
            TocarEstaFigura(Input.mousePosition))
        {
            Seleccionar(Input.mousePosition);
        }

        if (Input.GetMouseButton(0) &&
            arrastrando &&
            figuraSeleccionada == this)
        {
            Mover(Input.mousePosition);
        }

        if (Input.GetMouseButtonUp(0))
            arrastrando = false;
    }

    private void ProcesarToque(Touch toque)
    {
        if (toque.phase == TouchPhase.Began &&
            TocarEstaFigura(toque.position))
        {
            Seleccionar(toque.position);
        }

        if (figuraSeleccionada != this) return;

        if (arrastrando &&
            (toque.phase == TouchPhase.Moved ||
             toque.phase == TouchPhase.Stationary))
        {
            Mover(toque.position);
        }

        if (toque.phase == TouchPhase.Ended ||
            toque.phase == TouchPhase.Canceled)
        {
            arrastrando = false;
        }
    }

    private void ProcesarGesto()
    {
        if (figuraSeleccionada != this) return;

        Touch dedo1 = Input.GetTouch(0);
        Touch dedo2 = Input.GetTouch(1);

        Vector2 diferencia = dedo2.position - dedo1.position;
        float distancia = diferencia.magnitude;
        float angulo = Mathf.Atan2(
            diferencia.y, diferencia.x
        ) * Mathf.Rad2Deg;

        arrastrando = false;

        if (!gestoActivo)
        {
            gestoActivo = true;
            distanciaAnteriorDedos = distancia;
            anguloAnteriorDedos = angulo;
            return;
        }

        if (distanciaAnteriorDedos > 0.01f)
            CambiarEscala(distancia / distanciaAnteriorDedos);

        float diferenciaAngulo = Mathf.DeltaAngle(
            anguloAnteriorDedos, angulo
        );

        transform.Rotate(
            0f, 0f, diferenciaAngulo, Space.Self
        );

        distanciaAnteriorDedos = distancia;
        anguloAnteriorDedos = angulo;
    }

    private void CambiarEscala(float factor)
    {
        float escala = Mathf.Clamp(
            transform.localScale.x * factor,
            escalaMinima,
            escalaMaxima
        );

        transform.localScale = new Vector3(
            escala,
            escala,
            transform.localScale.z
        );
    }
}
