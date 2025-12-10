using UnityEngine;

public class ScriptBala : MonoBehaviour
{
    public float velocidad = 10f;
    public int daño = 10;

    void Update()
    {
        transform.Translate(Vector2.up * velocidad * Time.deltaTime);
        Destroy(gameObject, 3f);
    }

    void OnTriggerEnter2D(Collider2D otroObjeto)
    {
        // ✅ CORRECCIÓN FINAL: Las balas deben buscar el script de VIDA
        VidaJefe jefe = otroObjeto.GetComponent<VidaJefe>();

        if (jefe != null)
        {
            Debug.Log("¡IMPACTO CONFIRMADO en Medusa!");
            jefe.RecibirDaño(daño);
            Destroy(gameObject);
        }

        else if (otroObjeto.CompareTag("Pared"))
        {
            Destroy(gameObject);
        }
    }
}