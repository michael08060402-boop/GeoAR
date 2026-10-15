
using UnityEngine;
using UnityEngine.SceneManagement;

public class NavegacionEscenas : MonoBehaviour
{
    public static string NivelSeleccionado = "Inicial";

    public void IrASeleccionNivel()
    {
        SceneManager.LoadScene("SeleccionNivel");
    }

    public void IrAInicio()
    {
        SceneManager.LoadScene("Inicio");
    }

    public void IrAMenuInicial()
    {
        NivelSeleccionado = "Inicial";
        SceneManager.LoadScene("MenuNivel");
    }

    public void IrAMenuPrimaria()
    {
        NivelSeleccionado = "Primaria";
        SceneManager.LoadScene("MenuNivel");
    }


    public void VolverAMenuNivel()
    {
        SceneManager.LoadScene("MenuNivel");
    }


    public void IrASeleccionFigura()
    {
        SceneManager.LoadScene("SeleccionFigura");
    }

    public void VolverASeleccionFigura()
    {
        SceneManager.LoadScene("SeleccionFigura");
    }

    public void IrACrearFiguras()
    {
        if (NivelSeleccionado == "Primaria")
        {
            SceneManager.LoadScene("Taller3D_1");
        }
        else
        {
            SceneManager.LoadScene("CrearFigurasInicial");
        }
    }
}
