using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Phase0 : PhaseBase
{
    public MidiReader2 midiReader;  // Referencia al MidiReader para obtener las notas
    public GameObject obstaclePrefab;  // Prefab de los obstáculos
    public GameObject healthPrefab;    // Prefab de la salud
    public AudioSource audioSource;  // Arrastra aquí el AudioSource en el Inspector

    public List<int> tracksToUse;  // Pistas del MIDI que se usarán en esta fase
    public float phaseStartTime; // Tiempo en que la fase debe comenzar (en segundos)

    private List<float> noteTimes = new List<float>();  // Los tiempos de las notas ajustadas a la fase
    private int currentNoteIndex = 0; // Índice de la nota actual en la fase

    public override void StartPhase()
    {
        noteTimes.Clear(); // Limpiamos la lista de notas para evitar duplicados

        // Obtiene las notas de las pistas asignadas a la fase
        foreach (int trackIndex in tracksToUse)
        {
            var notes = midiReader.GetNotesFromTrack(trackIndex);
            foreach (var note in notes)
            {
                // Solo añadimos las notas que ocurren DESPUÉS del tiempo de inicio de la fase
                if (note.startTime >= phaseStartTime)
                {
                    noteTimes.Add(note.startTime - phaseStartTime); // Ajustamos los tiempos
                }
            }
        }

        currentNoteIndex = 0; // Reiniciamos el índice de notas
    }

    public override void EndPhase()
    {
        // Limpiar las notas pendientes para evitar que sigan generando obstáculos
        noteTimes.Clear();
        currentNoteIndex = 0;
    }


    void Update()
    {
        float currentTime = audioSource.time - phaseStartTime; // Ajustamos el tiempo relativo a la fase

        if (currentNoteIndex < noteTimes.Count && currentTime >= noteTimes[currentNoteIndex])
        {
            SpawnObstacle();
            currentNoteIndex++;
        }
    }

    void SpawnObstacle()
    {
        float randomY = Random.Range(-4f, 4f);
        Vector3 spawnPosition = new Vector3(10f, randomY, 0f);
        //Vector3 spawnPosition2 = new Vector3(10f, -randomY, 0f);

        Instantiate(obstaclePrefab, spawnPosition, Quaternion.identity);
        //Instantiate(healthPrefab, spawnPosition2, Quaternion.identity);
    }
}
