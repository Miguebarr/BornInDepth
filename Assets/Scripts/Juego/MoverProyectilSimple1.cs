using UnityEngine;

public class MoverProyectilSimple : MonoBehaviour
{
    public Vector2 direccion;
    public float velocidad = 6f;

    void Update()
    {
        transform.Translate(direccion * velocidad * Time.deltaTime);
        Destroy(gameObject, 5f);
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        // ESTE MENSAJE TE DIRÁ QUÉ ESTÁ TOCANDO LA BALA
        Debug.Log("La bala tocó a: " + col.name + " | Tag: " + col.tag);

        if (col.CompareTag("Player"))
        {
            ControladorBatalla scriptVida = col.GetComponent<ControladorBatalla>();

            if (scriptVida != null)
            {
                scriptVida.RecibirDaño(1);
                Debug.Log("¡DAÑO CONFIRMADO!"); // Mensaje de éxito
                Destroy(gameObject);
            }
            else
            {
                Debug.LogError("¡ERROR! Tienes el Tag Player, pero te falta el script ControladorBatalla.");
            }
        }
    }
}