using UnityEngine;
using UnityEngine.SceneManagement; // Necesario para cambiar de escena

public class EnemigoMedusa : MonoBehaviour
{
    // Esta función se activa sola cuando algo entra en el Collider de la medusa
    private void OnTriggerEnter2D(Collider2D otroObjeto)
    {
        // Preguntamos: ¿Lo que entró es el Jugador?
        if (otroObjeto.CompareTag("Player"))
        {
            Debug.Log("¡Pelea iniciada!");

            // GUARDAR POSICIÓN:
            // Antes de irnos, guardamos donde estaba el pez para volver aquí luego.
            // Usamos PlayerPrefs que es una memoria simple de Unity.
            PlayerPrefs.SetFloat("PosicionX", otroObjeto.transform.position.x);
            PlayerPrefs.SetFloat("PosicionY", otroObjeto.transform.position.y);
            PlayerPrefs.SetInt("RegresoDePelea", 1); // Una marca para saber que volvemos de pelear

            // CAMBIAR ESCENA:
            // Carga la escena que creamos en el Paso 3
            SceneManager.LoadScene("PeleaMedusa");
        }
    }
}
