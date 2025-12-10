using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager instancia;

    [Header("Configuración")]
    public int energiaActual = 0;
    public int energiaParaEvolucionar = 20;

    [Header("Evolución Visual")]
    public Sprite imagenFase2; // <--- AQUÍ ARRASTRARÁS TU PEZ EVOLUCIONADO

    [Header("Referencias UI")]
    public GameObject panelEvolucion;
    public TextMeshProUGUI textoEnergia;

    [Header("Referencias Jugador")]
    public MoverPez scriptMovimiento;

    void Awake()
    {
        instancia = this;
    }

    void Start()
    {
        if (panelEvolucion != null) panelEvolucion.SetActive(false);
        ActualizarTexto();
    }

    public void GanarEnergia(int cantidad)
    {
        energiaActual += cantidad;
        ActualizarTexto();
        if (energiaActual >= energiaParaEvolucionar) AbrirMenuEvolucion();
    }

    void ActualizarTexto()
    {
        if (textoEnergia != null) textoEnergia.text = "Energía: " + energiaActual + "/" + energiaParaEvolucionar;
    }

    void AbrirMenuEvolucion()
    {
        Time.timeScale = 0;
        panelEvolucion.SetActive(true);
    }

    // --- AQUÍ ESTÁ LA MAGIA ---

    public void BotonVelocidad()
    {
        Debug.Log("¡Más Rápido!");
        scriptMovimiento.AumentarVelocidad();
        CerrarMenu();
    }

    public void BotonVida()
    {
        Debug.Log("¡Más Fuerte!");
        scriptMovimiento.AumentarVida();
        CerrarMenu();
    }

    public void BotonCrecer() // Este es el botón de cambiar forma
    {
        Debug.Log("¡Evolución!");
        // Le mandamos la imagen que cargaste en el inspector
        scriptMovimiento.EvolucionarForma(imagenFase2);
        CerrarMenu();
    }

    // EN GameManager.cs (PEGAR ESTA FUNCIÓN)

    // Función para ser llamada por los botones del menú de evolución (Vida, Velocidad, etc.)
    public void EvolucionSeleccionada(string habilidadElegida)
    {
        Debug.Log($"¡Habilidad '{habilidadElegida}' seleccionada!");

        // Aquí podrías aplicar la mejora al jugador (ejemplo simplificado)
        if (habilidadElegida == "Velocidad")
        {
            if (scriptMovimiento != null) scriptMovimiento.AumentarVelocidad();
        }
        // ... agregar lógica para Vida, etc.

        // 1. Reanudar el juego y ocultar el menú (si existiera un menú aquí, aunque el de Medusa lo maneja el jefe)
        Time.timeScale = 1;

        // 2. Volver al mapa principal (la escena de exploración)
        SceneManager.LoadScene("Juego");
    }

    // ... Continúa con el resto de tu código (CerrarMenu, BotonVelocidad, etc.) ...

    void CerrarMenu()
    {
        energiaActual = 0;
        energiaParaEvolucionar += 10;
        ActualizarTexto();
        panelEvolucion.SetActive(false);
        Time.timeScale = 1;
    }
}