
using UnityEngine;
using UnityEngine.UI;

public class ColoresMenuNivel : MonoBehaviour
{
    [Header("Tarjetas del menú")]
    [SerializeField] private Image tarjetaExplorar;
    [SerializeField] private Image tarjetaCrear;
    [SerializeField] private Image tarjetaAprender;

    [Header("Colores de Primaria")]
    [SerializeField] private Color colorExplorar = new Color32(22, 143, 232, 255);
    [SerializeField] private Color colorCrear = new Color32(19, 184, 166, 255);
    [SerializeField] private Color colorAprender = new Color32(134, 86, 217, 255);

    private void Start()
    {
        if (NavegacionEscenas.NivelSeleccionado != "Primaria")
            return;

        if (tarjetaExplorar != null)
            tarjetaExplorar.color = colorExplorar;

        if (tarjetaCrear != null)
            tarjetaCrear.color = colorCrear;

        if (tarjetaAprender != null)
            tarjetaAprender.color = colorAprender;
    }
}
