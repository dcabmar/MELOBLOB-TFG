using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InstaObstacle : MonoBehaviour
{
    public float speed = 7f;

    void Update()
    {
        transform.position += Vector3.left * speed * Time.deltaTime;

        if (transform.position.x < -10f) // Fuera del límite de la pantalla
        {
            Destroy(gameObject);
        }
    }
}
