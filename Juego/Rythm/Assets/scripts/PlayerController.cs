using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro; // Si usas TextMeshPro


public class PlayerController : MonoBehaviour
{
    public float speed = 5f;
    public float deformationAmount = 0.2f; // Cantidad de deformación
    public float diagonalRotation = 45f;  // Ángulo de rotación en diagonal
    public int Vida = 100;
    public TextMeshProUGUI vidaText;

    private Vector3 initialScale; // Escala original al inicio del juego
    private float minScaleFactor = 0.5f; // Tamaño mínimo (50% de la escala original)
    private float minX, maxX, minY, maxY;
    public GameObject ojo;
    public bool isgameover= GameManager.gameOverTriggered;
   

    void Start()
    {
        UpdateVidaUI();
        // Guardamos la escala inicial del objeto
        initialScale = transform.localScale;
        // Obtiene los límites de la pantalla 
        Vector3 bottomLeft = Camera.main.ViewportToWorldPoint(new Vector3(0, 0, 0));
        Vector3 topRight = Camera.main.ViewportToWorldPoint(new Vector3(1, 1, 0));

        // Guarda los límites X e Y
        minX = bottomLeft.x;
        maxX = topRight.x;
        minY = bottomLeft.y;
        maxY = topRight.y;
    }

    void Update()
    {  
        isgameover= GameManager.gameOverTriggered; 
        UpdateVidaUI();
        if (Vida <= 0)
        {   
            GameManager.Game_over(); 
            
        }
        if(isgameover){
            try{
            Destroy(ojo);
            Destroy(gameObject);
            }catch{}
        }

        // Ajustar tamaño en función de la vida
        AdjustSizeByHealth();

        // Entrada del teclado
        float moveX = Input.GetAxisRaw("Horizontal"); // Flechas izquierda/derecha
        float moveY = Input.GetAxisRaw("Vertical");   // Flechas arriba/abajo

        

        // Deformación del jugador
        if (moveX != 0 || moveY != 0)
        {
            float moveMagnitude = Mathf.Sqrt(moveX * moveX + moveY * moveY);

            float deformX = 1f + Mathf.Abs(moveX / moveMagnitude) * deformationAmount;
            float deformY = 1f + Mathf.Abs(moveY / moveMagnitude) * deformationAmount;

            deformX = moveX != 0 ? deformX : 1f - deformationAmount;
            deformY = moveY != 0 ? deformY : 1f - deformationAmount;

            transform.localScale = new Vector3(
                transform.localScale.x * deformX,
                transform.localScale.y / deformX,
                transform.localScale.z
            );

            if (moveX != 0 && moveY != 0)
            {
                if (moveX-moveY==0){
                transform.rotation = Quaternion.Euler(0, 0, diagonalRotation);
                }
                else{
                transform.rotation = Quaternion.Euler(0, 0, -diagonalRotation);
                }

            }
            else
            {
                transform.rotation = Quaternion.Euler(0, 0, 0);
            }
        }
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

    void AdjustSizeByHealth()
    {
        // Calcular el factor de escala basado en la vida
        float scaleFactor = (float)Vida / 100f; 

        // Aplicar el límite mínimo (50% de la escala inicial)
        scaleFactor = Mathf.Max(scaleFactor, minScaleFactor);

        // Aplicar el nuevo tamaño basado en la escala original
        transform.localScale = initialScale * scaleFactor;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Obstacle"))
        {
            Vida -= 5;
            
            Destroy(other.gameObject);
        }
        if (other.CompareTag("health"))
        {
            Vida += 1;
            Destroy(other.gameObject);
        }
        if (other.CompareTag("longObs"))
        {
            Vida -= 1;
            Destroy(other.gameObject);
        }
        if (other.CompareTag("instakill"))
        {
            Vida=0;

        }
        UpdateVidaUI(); 
    }

    void UpdateVidaUI()
    {
        vidaText.text = Vida.ToString();
    }
    
}
