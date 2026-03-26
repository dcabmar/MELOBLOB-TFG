using UnityEngine;

public class VerticalObstacle : MonoBehaviour
{
    public float speed = 5f; // Velocidad de movimiento
    public float duration;   // Duración de la nota (y por tanto la duración de la vida del obstáculo)

    private float startTime;

    void Start()
    {
        startTime = Time.time;  // Guardamos el tiempo de inicio
    }

    void Update()
    {
        // Mover el obstáculo hacia arriba
        transform.position+=Vector3.up * speed * Time.deltaTime;

        // Si el tiempo de vida del obstáculo ha pasado, destrúyelo
        if (transform.position.y > 5f) // Fuera del límite de la pantalla
        {
            Destroy(gameObject);
        }
    }
}
