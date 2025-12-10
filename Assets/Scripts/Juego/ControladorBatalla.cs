using UnityEngine;
using UnityEngine.UI; // NECESARIO PARA LA BARRA DE VIDA
using UnityEngine.SceneManagement;

public class ControladorBatalla : MonoBehaviour
{
    public float velocidad = 5f;
    public GameObject balaPrefab;

    // VARIABLES NUEVAS
    public int vidaMaxima = 20;
    public int vidaActual;
    public Slider barraVida; // Aquí arrastrarás el Slider

    private Rigidbody2D rb;
    private Vector2 movimiento;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        vidaActual = vidaMaxima;

        // Configurar la barra al inicio
        if (barraVida != null)
        {
            barraVida.maxValue = vidaMaxima;
            barraVida.value = vidaActual;
        }
    }

    void Update()
    {
        // Movimiento y Disparo (Igual que antes)
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");
        movimiento = new Vector2(x, y).normalized;

        if (Input.GetKeyDown(KeyCode.Space) && balaPrefab != null)
        {
            Instantiate(balaPrefab, transform.position, Quaternion.identity);
        }
    }

    void FixedUpdate()
    {
        rb.velocity = movimiento * velocidad;
    }

    // ESTA FUNCIÓN RECIBE EL DAÑO
    public void RecibirDaño(int daño)
    {
        vidaActual -= daño;

        // Actualizar barra visual
        if (barraVida != null) barraVida.value = vidaActual;

        if (vidaActual <= 0)
        {
            Debug.Log("Game Over");
            // Reiniciar la pelea si mueres
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}