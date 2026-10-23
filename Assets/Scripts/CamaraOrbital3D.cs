
using UnityEngine;
using UnityEngine.EventSystems;

public class CamaraOrbital3D : MonoBehaviour
{
    [Header("Centro de la construccion")]
    public Transform centroCamara;

    [Header("Configuracion")]
    public float sensibilidadGiro = 0.25f;
    public float sensibilidadZoom = 3f;
    public float distanciaMinima = 3f;
    public float distanciaMaxima = 15f;
    public float inclinacionMinima = 10f;
    public float inclinacionMaxima = 80f;

    private float anguloHorizontal;
    private float anguloVertical;
    private float distancia;
    private bool modoCamara = false;
    [Header("Botones de modos")]
    public RectTransform botonCamara;
    public ControladorAltura3D controladorAltura;

    private Vector3 escalaOriginalCamara;

    void Start()
    {
        if (centroCamara == null)
        {
            Debug.LogWarning("Asigna CentroCamara3D en el Inspector.");
            enabled = false;
            return;
        }

        Vector3 direccion = transform.position - centroCamara.position;
        distancia = Mathf.Clamp(
            direccion.magnitude,
            distanciaMinima,
            distanciaMaxima
        );

        Quaternion rotacion = Quaternion.LookRotation(-direccion);
        Vector3 angulos = rotacion.eulerAngles;

        anguloHorizontal = angulos.y;
        anguloVertical = Mathf.Clamp(
            angulos.x,
            inclinacionMinima,
            inclinacionMaxima
        );
        if (botonCamara != null)
            escalaOriginalCamara = botonCamara.localScale;
    }

    void Update()
    {
        if (!modoCamara || centroCamara == null)
            return;

        // Control con mouse en Unity
        if (Input.touchCount == 0)
        {
            if (Input.GetMouseButton(0) &&
                (EventSystem.current == null ||
                 !EventSystem.current.IsPointerOverGameObject()))
            {
                anguloHorizontal += Input.GetAxis("Mouse X") * sensibilidadGiro * 10f;
                anguloVertical -= Input.GetAxis("Mouse Y") * sensibilidadGiro * 10f;
            }

            distancia -= Input.mouseScrollDelta.y * sensibilidadZoom;
        }
        // Control tactil en celular
        else if (Input.touchCount == 1)
        {
            Touch toque = Input.GetTouch(0);

            if (toque.phase == TouchPhase.Moved &&
                (EventSystem.current == null ||
                 !EventSystem.current.IsPointerOverGameObject(toque.fingerId)))
            {
                anguloHorizontal += toque.deltaPosition.x * sensibilidadGiro;
                anguloVertical -= toque.deltaPosition.y * sensibilidadGiro;
            }
        }
        else if (Input.touchCount == 2)
        {
            Touch toque1 = Input.GetTouch(0);
            Touch toque2 = Input.GetTouch(1);

            Vector2 anterior1 = toque1.position - toque1.deltaPosition;
            Vector2 anterior2 = toque2.position - toque2.deltaPosition;

            float distanciaAnterior = Vector2.Distance(anterior1, anterior2);
            float distanciaActual = Vector2.Distance(
                toque1.position,
                toque2.position
            );

            distancia -= (distanciaActual - distanciaAnterior) * 0.01f;
        }

        anguloVertical = Mathf.Clamp(
            anguloVertical,
            inclinacionMinima,
            inclinacionMaxima
        );

        distancia = Mathf.Clamp(
            distancia,
            distanciaMinima,
            distanciaMaxima
        );
    }

    void LateUpdate()
    {
        if (!modoCamara || centroCamara == null)
            return;

        Quaternion rotacion = Quaternion.Euler(
            anguloVertical,
            anguloHorizontal,
            0f
        );

        transform.position = centroCamara.position +
                             rotacion * new Vector3(0f, 0f, -distancia);

        transform.LookAt(centroCamara.position);
    }

    public void AlternarModoCamara()
    {
        modoCamara = !modoCamara;

        if (modoCamara && controladorAltura != null)
            controladorAltura.DesactivarAltura();

        if (botonCamara != null)
            botonCamara.localScale = modoCamara
                ? escalaOriginalCamara * 1.15f
                : escalaOriginalCamara;
    }

    public void DesactivarCamara()
    {
        modoCamara = false;

        if (botonCamara != null)
            botonCamara.localScale = escalaOriginalCamara;
    }

    public bool EstaEnModoCamara()
    {
        return modoCamara;
    }
}
