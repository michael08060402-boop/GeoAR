using UnityEngine;

public class ControladorAltura3D : MonoBehaviour
{
    public RectTransform boton;
    public CamaraOrbital3D camaraOrbital;

    private bool modoAltura = false;
    private Vector3 escalaOriginal;

    void Start()
    {
        if (boton == null)
            boton = GetComponent<RectTransform>();

        escalaOriginal = boton.localScale;
    }

    public void AlternarAltura()
    {
        MoverFigura3D[] figuras = FindObjectsByType<MoverFigura3D>(
            FindObjectsSortMode.None
        );

        if (figuras.Length == 0)
        {
            Debug.LogWarning("No hay figuras para cambiar el modo.");
            return;
        }

        figuras[0].AlternarModoAltura();
        modoAltura = figuras[0].EstaEnModoAltura();

        if (modoAltura && camaraOrbital != null)
            camaraOrbital.DesactivarCamara();

        boton.localScale = modoAltura
            ? escalaOriginal * 1.15f
            : escalaOriginal;
    }

    public void DesactivarAltura()
    {
        MoverFigura3D[] figuras = FindObjectsByType<MoverFigura3D>(
            FindObjectsSortMode.None
        );

        if (figuras.Length > 0 && figuras[0].EstaEnModoAltura())
            figuras[0].AlternarModoAltura();

        modoAltura = false;

        if (boton != null)
            boton.localScale = escalaOriginal;
    }
}