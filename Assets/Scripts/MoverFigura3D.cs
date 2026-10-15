
using UnityEngine;
using UnityEngine.EventSystems;

public class MoverFigura3D : MonoBehaviour
{
    private Camera camara;
    private Rigidbody cuerpo;
    private bool arrastrando;
    private Vector3 posicionObjetivo;
    private float altura;

    void Awake()
    {
        camara = Camera.main;
        cuerpo = GetComponent<Rigidbody>();
    }

    void Update()
    {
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
                altura = cuerpo.position.y;
                cuerpo.useGravity = false;
                cuerpo.linearVelocity = Vector3.zero;
                cuerpo.angularVelocity = Vector3.zero;
            }
        }

        if (Input.GetMouseButton(0) && arrastrando)
        {
            Plane plano = new Plane(Vector3.up, new Vector3(0, altura, 0));
            Ray rayo = camara.ScreenPointToRay(Input.mousePosition);

            if (plano.Raycast(rayo, out float distancia))
            {
                posicionObjetivo = rayo.GetPoint(distancia);
            }
        }

        if (Input.GetMouseButtonUp(0) && arrastrando)
        {
            arrastrando = false;
            cuerpo.useGravity = true;
        }
    }
    
    void FixedUpdate()
    {
        if (arrastrando)
        {
            cuerpo.MovePosition(posicionObjetivo);
        }
    }
}
