using UnityEngine;

public class MedusaUI : MonoBehaviour
{
    public RectTransform canvasRect;
    public float suavidad = 15f; // Más rápido
    public Vector2 amplitud = new Vector2(500f, 500f); // Más desplazamiento

    private Vector3 posicionInicial;

    void Start()
    {
        if (canvasRect == null)
        {
            Canvas canvas = FindObjectOfType<Canvas>();
            if (canvas != null)
            {
                canvasRect = canvas.GetComponent<RectTransform>();
            }
            else
            {
                Debug.LogError("No se encontró ningún Canvas en la escena.");
            }
        }

        posicionInicial = transform.localPosition;
    }

    void Update()
    {
        if (canvasRect == null) return;

        Vector2 mousePos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, Input.mousePosition, null, out mousePos);

        Vector2 offset = new Vector2(
            (mousePos.x / canvasRect.rect.width) * amplitud.x,
            (mousePos.y / canvasRect.rect.height) * amplitud.y
        );

        Vector3 destino = posicionInicial + (Vector3)offset;
        transform.localPosition = Vector3.Lerp(transform.localPosition, destino, Time.deltaTime * suavidad);
    }
}
