using UnityEngine;

public class Nutrient : MonoBehaviour
{
    public int valor = 1; // Energía que aporta el nutriente

    void OnTriggerEnter2D(Collider2D other)
    {
        // Verificamos si lo que tocó la comida es el Jugador.
        // Preguntamos: "¿Tienes el script MoverPez?" O "¿Tienes el Tag 'Player'?"
        if (other.GetComponent<MoverPez>() != null || other.CompareTag("Player"))
        {
            // --- EL CAMBIO IMPORTANTE ---
            // Le avisamos al Manager que sume energía y revise si toca evolucionar
            GameManager.instancia.GanarEnergia(valor);

            // El nutriente desaparece
            Destroy(gameObject);
        }
    }
}
