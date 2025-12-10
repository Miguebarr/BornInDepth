using UnityEngine;
using UnityEngine.SceneManagement;

public class PausaTrigger : MonoBehaviour
{
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            PlayerPrefs.SetString("EscenaAnterior", SceneManager.GetActiveScene().name);
            SceneManager.LoadScene("Pausa");
        }
    }
}

