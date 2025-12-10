using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class JefeMedusa : MonoBehaviour
{
    // ✅ ELIMINAMOS LA VIDA: La vida la manejará VidaJefe.cs
    public GameObject proyectilPrefab;
    public Transform jugador;

    // ✅ NUEVAS REFERENCIAS: Necesarias para CrearBala
    [Header("Referencias de Ataque")]
    public float velocidadProyectil = 6f; // Velocidad base de los proyectiles

    void Start()
    {
        // ... (Tu código de inicialización)
        if (jugador == null)
        {
            GameObject jugadorObj = GameObject.FindGameObjectWithTag("Player");
            if (jugadorObj != null) jugador = jugadorObj.transform;
        }

        if (proyectilPrefab == null) Debug.LogError("ERROR: ¡La casilla ProyectilPrefab está VACÍA!");

        // Comenzar la rutina de ataque.
        StartCoroutine(RutinaDeCombate());
    }

    // ✅ ELIMINAMOS RecibirDaño y DerrotarMedusa de aquí.

    // --- RUTINAS DE ATAQUE (Tu código original que ataque) ---
    IEnumerator RutinaDeCombate()
    {
        yield return new WaitForSeconds(1f);
        // NOTA: EL BUCLE AHORA NO DEPENDE DE 'vida > 0', sino de si el objeto existe
        while (true)
        {
            int azar = Random.Range(0, 3);
            if (azar == 0) yield return StartCoroutine(Ataque_Espiral());
            if (azar == 1) yield return StartCoroutine(Ataque_NovaCircular());
            if (azar == 2) yield return StartCoroutine(Ataque_Ametralladora());

            yield return new WaitForSeconds(1.0f);
        }
    }

    IEnumerator Ataque_Espiral()
    {
        int balas = 20;
        float angulo = 0f;
        for (int i = 0; i < balas; i++)
        {
            float rad = angulo * Mathf.Deg2Rad;
            Vector2 dir = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
            CrearBala(dir, velocidadProyectil);
            angulo += 15f;
            yield return new WaitForSeconds(0.05f);
        }
    }

    IEnumerator Ataque_NovaCircular()
    {
        int cantidad = 12;
        float pasoAngulo = 360f / cantidad;
        for (int i = 0; i < cantidad; i++)
        {
            float rad = (i * pasoAngulo) * Mathf.Deg2Rad;
            Vector2 dir = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
            CrearBala(dir, velocidadProyectil);
        }
        yield return new WaitForSeconds(0.5f);
    }

    IEnumerator Ataque_Ametralladora()
    {
        for (int i = 0; i < 6; i++)
        {
            if (jugador != null)
            {
                Vector2 direccion = (jugador.position - transform.position).normalized;
                CrearBala(direccion, velocidadProyectil * 1.5f); // Un poco más rápido
            }
            yield return new WaitForSeconds(0.2f);
        }
    }

    void CrearBala(Vector2 dir, float velocidad)
    {
        if (proyectilPrefab != null)
        {
            Vector3 posicionSegura = new Vector3(transform.position.x, transform.position.y, 0f);
            GameObject bala = Instantiate(proyectilPrefab, posicionSegura, Quaternion.identity);
            SpriteRenderer sr = bala.GetComponent<SpriteRenderer>();
            if (sr != null) sr.sortingOrder = 20;
            MoverProyectilSimple motor = bala.AddComponent<MoverProyectilSimple>();
            motor.direccion = dir;
            motor.velocidad = velocidad;
        }
    }
}