using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Eye : MonoBehaviour
{
    public float speed = 5f;
    private float minX, maxX, minY, maxY;

    // Start is called before the first frame update
    void Start()
    {
        // Obtiene los límites de la pantalla en unidades del mundo
        Vector3 bottomLeft = Camera.main.ViewportToWorldPoint(new Vector3(0, 0, 0));
        Vector3 topRight = Camera.main.ViewportToWorldPoint(new Vector3(1, 1, 0));

        // Guarda los límites X e Y
        minX = bottomLeft.x;
        maxX = topRight.x;
        minY = bottomLeft.y;
        maxY = topRight.y;
    }

    // Update is called once per frame
    void Update()
    {
        float moveX = Input.GetAxisRaw("Horizontal"); // Flechas izquierda/derecha
        float moveY = Input.GetAxisRaw("Vertical");   // Flechas arriba/abajo

        // Movimiento
        Vector3 movement = new Vector3(moveX, moveY, 0f) * speed * Time.deltaTime;
        if (moveX != 0 && moveY != 0)
        {
            movement = new Vector3(moveX, moveY, 0f) * speed * 0.8f * Time.deltaTime;
        }
        Vector3 newposition= transform.position + movement;
        // Limita la posición dentro de los bordes
        newposition.x = Mathf.Clamp(newposition.x, minX, maxX);
        newposition.y = Mathf.Clamp(newposition.y, minY, maxY);

        transform.position = newposition;
    }
}
