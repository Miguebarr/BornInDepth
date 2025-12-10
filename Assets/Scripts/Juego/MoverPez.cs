using UnityEngine;

public class MoverPez : MonoBehaviour
{
    [Header("Estadísticas")]
    public float velocidad = 5f;
    public int vida = 3;

    private Rigidbody2D rb;
    private Vector2 movimiento;
    private SpriteRenderer misGraficos; // Para cambiar la imagen

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        misGraficos = GetComponent<SpriteRenderer>(); // Obtenemos el componente visual
    }

    void Update()
    {
        // Movimiento WASD
        movimiento.x = Input.GetAxisRaw("Horizontal");
        movimiento.y = Input.GetAxisRaw("Vertical");

        // Rotación
        if (movimiento != Vector2.zero)
        {
            float angle = Mathf.Atan2(movimiento.y, movimiento.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.AngleAxis(angle - 90, Vector3.forward);
        }
    }

    void FixedUpdate()
    {
        rb.AddForce(movimiento.normalized * velocidad);
    }

    // --- FUNCIONES DE EVOLUCIÓN (NUEVO) ---

    public void EvolucionarForma(Sprite nuevaImagen)
    {
        // 1. Cambia la imagen visual
        if (nuevaImagen != null)
        {
            misGraficos.sprite = nuevaImagen;
        }

        // 2. Se hace un poco más grande
        transform.localScale += new Vector3(0.3f, 0.3f, 0);
    }

    public void AumentarVelocidad()
    {
        velocidad += 3f; // Corre más rápido
    }

    public void AumentarVida()
    {
        vida += 2; // Gana más salud
        // Aquí podrías hacer que el pez brille o algo visual
    }
    // --- SISTEMA DE DAÑO ---

    public void RecibirDaño(int cantidad)
    {
        vida -= cantidad;
        Debug.Log("¡Auch! Vida restante: " + vida);

        // Efecto visual: Pequeño empujón hacia atrás (opcional)
        if (rb != null) rb.AddForce(Vector2.left * 200f);

        if (vida <= 0)
        {
            Morir();
        }
    }

    void Morir()
    {
        Debug.Log("GAME OVER");
        // Reiniciamos la escena actual
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
        );
    }
}