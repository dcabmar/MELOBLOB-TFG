using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class health_bullet : MonoBehaviour
{
    public float speed = 7f;
    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.left * speed * Time.deltaTime;

        if (transform.position.x < -10f) // Fuera del límite de la pantalla
        {
            Destroy(gameObject);
        }
    }
}
