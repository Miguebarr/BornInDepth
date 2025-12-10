using UnityEngine;
using UnityEngine.SceneManagement; // <-- ¡Necesitamos esto para cambiar de escena!

public class MenuEvolucion : MonoBehaviour
{
    // Aquí pondremos tu 'panelEvolucion'. Si ya lo arrastraste, no lo toques.
    public GameObject elPanel;
    public string nombreEscenaMapa = "Juego"; // Asegúrate que el nombre de tu escena de mundo sea "Juego"

    public void ActivarMenu()
    {
        // Esta función es llamada por VidaJefe.cs
        elPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void BotonVelocidad()
    {
        Debug.Log("Has elegido: Velocidad");
        // Aquí iría el código real para aplicar la mejora de velocidad al jugador
        FinalizarEvolucion(); // Llama a la nueva función de salida
    }

    public void BotonCrecer()
    {
        Debug.Log("Has elegido: Crecer");
        // Aquí iría el código para aplicar la mejora de tamaño/crecimiento
        FinalizarEvolucion(); // Llama a la nueva función de salida
    }

    public void BotonVida()
    {
        Debug.Log("Has elegido: Vida");
        // Aquí iría el código para aplicar la mejora de vida
        FinalizarEvolucion(); // Llama a la nueva función de salida
    }

    // Nueva función para manejar la salida después de la selección
    void FinalizarEvolucion()
    {
        // 1. Quita la pausa
        Time.timeScale = 1f;

        // 2. Oculta el panel (opcional, ya que el cambio de escena lo oculta)
        elPanel.SetActive(false);

        // 3. ✅ LO MÁS IMPORTANTE: VUELVE AL MAPA
        SceneManager.LoadScene(nombreEscenaMapa);
    }

    // Eliminamos CerrarMenu() ya que ahora usamos FinalizarEvolucion()
}