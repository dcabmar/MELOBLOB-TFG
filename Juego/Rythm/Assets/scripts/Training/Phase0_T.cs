using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Phase0_T : PhaseBase
{
    public MidiReader2 midiReader;  // Referencia al MidiReader para obtener las notas
    public GameObject obstaclePrefab;  // Prefab de los obstáculos
    public GameObject healthPrefab;    // Prefab de la salud
    public AudioSource audioSource;  // Arrastra aquí el AudioSource en el Inspector

    public List<int> tracksToUse;  // Pistas del MIDI que se usarán en esta fase
    public float phaseStartTime; // Tiempo en que la fase debe comenzar (en segundos)

    // private List<float> noteTimes = new List<float>();  // Los tiempos de las notas ajustadas a la fase
    private List<List<float>> noteTimesPerTrack = new List<List<float>>();
    private int currentNoteIndex = 0; // Índice de la nota actual en la fase
    private int currentNoteIndex2 = 0; // Índice de la nota actual en la fase


    public override void StartPhase()
    {
        noteTimesPerTrack.Clear(); // Limpiamos la lista de notas para evitar duplicados

        // Obtiene las notas de las pistas asignadas a la fase
        foreach (int trackIndex in tracksToUse)
        {   
            List<float> trackNoteTimes = new List<float>();  
            var notes = midiReader.GetNotesFromTrack(trackIndex);
            foreach (var note in notes)
            {
                // Solo añadimos las notas que ocurren DESPUÉS del tiempo de inicio de la fase
                if (note.startTime >= phaseStartTime)
                {
                    trackNoteTimes.Add(note.startTime - phaseStartTime); // Ajustamos los tiempos
                }
            }
            
            noteTimesPerTrack.Add(trackNoteTimes);

        }

        currentNoteIndex = 0; // Reiniciamos el índice de notas
        currentNoteIndex2 = 0; // Índice de la nota actual en la fase

    }

    public override void EndPhase()
    {
        // Limpiar las notas pendientes para evitar que sigan generando obstáculos
        noteTimesPerTrack.Clear();
        currentNoteIndex = 0;
        currentNoteIndex2 = 0;

    }


    void Update()
    {
        float currentTime = audioSource.time - phaseStartTime; // Ajustamos el tiempo relativo a la fase
        
        SpawnObstacle(currentTime);
        
    }

    void SpawnObstacle( float currentTime)
    {   
        try{
        if (currentNoteIndex < noteTimesPerTrack[0].Count && currentTime >= noteTimesPerTrack[0][currentNoteIndex])
        {
            float randomY = Random.Range(-4f, 4f);
            Vector3 spawnPosition = new Vector3(10f, randomY, 0f);
            currentNoteIndex++;
            Instantiate(obstaclePrefab, spawnPosition, Quaternion.identity);

        }
        if (currentNoteIndex2 < noteTimesPerTrack[1].Count && currentTime >= noteTimesPerTrack[1][currentNoteIndex2])
        {
            float randomY = Random.Range(-4f, 4f);
            Vector3 spawnPosition = new Vector3(10f, randomY, 0f);
            currentNoteIndex2++;
            Instantiate(healthPrefab, spawnPosition, Quaternion.identity);

        }
        }catch{}
    }
}
