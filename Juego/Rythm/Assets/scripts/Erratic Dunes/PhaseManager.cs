using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PhaseManager : MonoBehaviour
{
    public AudioSource audioSource; // Audio con el MIDI
    public MidiReader2 midiReader;   // Referencia al script que procesa el MIDI

    public List<float> phaseTimes= new List<float> { 0f, 8.842f, 28f };  // Lista con los tiempos de inicio de cada fase
    private int currentPhaseIndex = -1; // -1 indica que no hay fase activa

    public List<PhaseBase> phases; // Lista de fases en el juego

    void Start()
    {
        // Definir los tiempos de inicio de cada fase (Ejemplo: Fase 1 a los 0s, Fase 2 a los 30s, etc.)
        //phaseTimes =  // Personaliza esto según tu nivel
    }

    void Update()
    {
        float currentTime = audioSource.time;

        // Verifica si es momento de activar la siguiente fase
        if (currentPhaseIndex + 1 < phaseTimes.Count && currentTime >= phaseTimes[currentPhaseIndex + 1])
        {
            ActivatePhase(currentPhaseIndex + 1); // Activa la siguiente fase
        }
    }

    void ActivatePhase(int phaseIndex)
    {
        // Desactivar la fase anterior si existe
        if (currentPhaseIndex >= 0)
        {
            phases[currentPhaseIndex].EndPhase();
        }

        // Activar la nueva fase
        if (phaseIndex < phases.Count)
        {
            phases[phaseIndex].StartPhase();
            currentPhaseIndex = phaseIndex;
        }
    }
}
