using UnityEngine;

public abstract class PhaseBase : MonoBehaviour
{
    public abstract void StartPhase();  // Método que se ejecuta cuando inicia la fase
    public abstract void EndPhase();    // Método que se ejecuta cuando termina la fase
}
