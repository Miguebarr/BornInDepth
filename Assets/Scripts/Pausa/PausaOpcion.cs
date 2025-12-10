using UnityEngine;
using UnityEngine.SceneManagement;

public class PausaManager : MonoBehaviour
{
    private string escenaAnterior;

    void Start()
    {
        // Guardar la escena anterior para volver
        escenaAnterior = PlayerPrefs.GetString("EscenaAnterior", "Juego");
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            VolverAlJuego();
        }
    }

    public void VolverAlJuego()
    {
        SceneManager.LoadScene(escenaAnterior);
    }

    public void VolverAlMenu()
    {
        SceneManager.LoadScene("Menu Principal");
    }
}
