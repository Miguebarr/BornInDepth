using UnityEngine;
using UnityEngine.SceneManagement;

public class PausaEnEscena : MonoBehaviour
{
    public GameObject panelPausa;

    private bool estaPausado = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (estaPausado)
                ReanudarJuego();
            else
                PausarJuego();
        }
    }

    public void PausarJuego()
    {
        panelPausa.SetActive(true);
        Time.timeScale = 0f;
        estaPausado = true;
    }

    public void ReanudarJuego()
    {
        panelPausa.SetActive(false);
        Time.timeScale = 1f;
        estaPausado = false;
    }

    public void VolverAlMenu()
    {
        Time.timeScale = 1f; // Asegura que el tiempo se reanude
        SceneManager.LoadScene("Menu Principal");
    }
}
