using UnityEngine;

public class EnemigoAbisal : MonoBehaviour
{
    public float velocidad = 2f;
    public int daño = 1;
    public float distanciaDeteccion = 5f;

    private Transform jugador;

    void Start()
    {
        // Busca al jugador automáticamente por su Tag "Player"
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            jugador = playerObj.transform;
        }
    }

    void Update()
    {
        if (jugador == null) return;

        // Calcula la distancia
        float distancia = Vector2.Distance(transform.position, jugador.position);

        // Si el jugador está cerca, lo persigue
        if (distancia < distanciaDeteccion)
        {
            transform.position = Vector2.MoveTowards(transform.position, jugador.position, velocidad * Time.deltaTime);

            // Girar para mirar al jugador (opcional)
            if (jugador.position.x > transform.position.x) transform.localScale = new Vector3(1, 1, 1);
            else transform.localScale = new Vector3(-1, 1, 1);
        }
    }

    // Cuando toca al jugador
    void OnTriggerEnter2D(Collider2D other)
    {
        // Busca si el objeto tiene el script del jugador
        MoverPez scriptJugador = other.GetComponent<MoverPez>();

        if (scriptJugador != null)
        {
            scriptJugador.RecibirDaño(daño);
            // Opcional: El enemigo muere al explotar contra ti
            // Destroy(gameObject); 
        }
    }
}