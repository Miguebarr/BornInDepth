using UnityEngine;

public class VidaJefe : MonoBehaviour
{
    public int vida = 50;
    private Collider2D colliderPrincipal;

    void Start()
    {
        colliderPrincipal = GetComponent<Collider2D>();
    }

    public void RecibirDaño(int cantidad)
    {
        vida -= cantidad;
        Debug.Log("Vida restante de Medusa (VidaJefe): " + vida);

        if (vida <= 0)
        {
            Morir();
        }
    }

    void Morir()
    {
        // 1. Detener los ataques de JefeMedusa
        JefeMedusa scriptAtaque = GetComponent<JefeMedusa>();
        if (scriptAtaque != null)
        {
            scriptAtaque.StopAllCoroutines();
            Debug.Log("Ataques de Medusa detenidos.");
        }

        // 2. Desaparecer visualmente la Medusa y el Collider
        // ✅ CORRECCIÓN DEL ERROR: Buscamos el SpriteRenderer en el HIJO si el PADRE no lo tiene
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr == null) sr = GetComponentInChildren<SpriteRenderer>();

        if (sr != null) sr.enabled = false;
        if (colliderPrincipal != null) colliderPrincipal.enabled = false;

        // 3. Activar el menú de evolución
        // OJO: Asumimos que MenuEvolucion tiene una función ActivarMenu()
        var menu = FindObjectOfType<MenuEvolucion>();

        if (menu != null)
        {
            Time.timeScale = 0; // Pausar el juego
            menu.ActivarMenu();
            Debug.Log("Menú de Evolución activado.");
        }
        else
        {
            Debug.LogError("¡No encuentro el MenuEvolucion en la escena! ¿Falta el script en el Canvas?");
        }

        // 4. Destruimos al jefe (el objeto principal 'Medusa')
        Destroy(gameObject);
    }

    // El truco de Morir con Click:
    private void OnMouseDown()
    {
        RecibirDaño(100);
    }
}