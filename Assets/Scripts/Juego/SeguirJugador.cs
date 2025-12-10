using UnityEngine;
using UnityEngine.SceneManagement; // <-- IMPORTANTE

public class SeguirJugador : MonoBehaviour
{
    [Header("Seguimiento de Cámara")]
    public Transform objetivo;
    public float distanciaZ = -10f;

    // --- Sistema de Pausa ---
    // Usaremos variables 'static' para que solo haya un estado de pausa
    // y sea accesible desde otros scripts (como el de tu escena de pausa).
    private static bool juegoPausado = false;
    private static string nombreEscenaPausa = "pausa"; // El nombre de tu escena

    void Start()
    {
        // Asegurarnos de que el juego siempre empiece sin pausar
        // y con el tiempo corriendo.
        Time.timeScale = 1f;
        juegoPausado = false;
    }

    void Update()
    {
        // Si se presiona la tecla Escape
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (juegoPausado)
            {
                // Si ya estaba pausado, reanuda el juego
                ReanudarJuego();
            }
            else
            {
                // Si no estaba pausado, pausa el juego
                PausarJuego();
            }
        }
    }

    void LateUpdate()
    {
        // El seguimiento de la cámara se mantiene igual
        if (objetivo != null)
        {
            Vector3 nuevaPosicion = objetivo.position;
            nuevaPosicion.z = distanciaZ;
            transform.position = nuevaPosicion;
        }
    }

    // --- FUNCIONES 'STATIC' (públicas) ---
    // Al ser 'static', pueden ser llamadas desde otros scripts 
    // (como el de tu escena de pausa) sin necesidad de una referencia.
    // Ejemplo: SeguirJugador.PausarJuego();

    public static void PausarJuego()
    {
        // Evita pausar si ya está pausado
        if (juegoPausado) return;

        juegoPausado = true;
        Time.timeScale = 0f; // Congela el tiempo del juego

        // Carga la escena "pausa" ADITIVAMENTE (encima de la actual)
        SceneManager.LoadScene(nombreEscenaPausa, LoadSceneMode.Additive);

        Debug.Log("Juego Pausado. Escena 'pausa' cargada.");
    }

    public static void ReanudarJuego()
    {
        // Evita reanudar si no está pausado
        if (!juegoPausado) return;

        juegoPausado = false;
        Time.timeScale = 1f; // Reanuda el tiempo del juego

        // DESCARGA la escena "pausa"
        SceneManager.UnloadSceneAsync(nombreEscenaPausa);

        Debug.Log("Juego Reanudado. Escena 'pausa' descargada.");
    }
}