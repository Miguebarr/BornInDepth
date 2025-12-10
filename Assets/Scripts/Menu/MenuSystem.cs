using UnityEngine;
using UnityEngine.SceneManagement;

public class ControlPausa : MonoBehaviour
{
    // Conecta esta función a tu botón "Reanudar"
    public void Reanudar()
    {
        // Llama a la función 'static' del script SeguirJugador
        SeguirJugador.ReanudarJuego();
    }

    // Conecta esta función a tu botón "Salir al Menú"
    public void SalirAlMenu()
    {
        // Asegúrate de que el tiempo vuelva a la normalidad
        Time.timeScale = 1f;

        // Carga tu escena de Menú Principal (asegúrate de que tenga el índice 0)
        SceneManager.LoadScene(0);
    }
}