using System.Collections;
using System.Collections.Generic;
using Melanchall.DryWetMidi.Core;
using Melanchall.DryWetMidi.Interaction;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public AudioSource audioSource; // Audio con el MIDI
    public GameObject obstaclePrefab; // Prefab del obstáculo
    public GameObject healthPrefab;   // Prefab de vida

    public MidiReader2 midiReader; // Referencia al script que procesa el MIDI
    public int trackIndex = 0; // 🎵 Pista MIDI a usar (se puede cambiar en el Inspector)

    private List<NoteData> noteTimes; // Notas de la pista elegida
    private int currentNoteIndex = 0; // Índice de la nota actual

    void Start()
    {
        Debug.Log($"🔍 Verificando pistas disponibles en `Spawner`: {midiReader.GetTotalTracks()} pistas."); 
        noteTimes = midiReader.GetNotesFromTrack(trackIndex);

        if (noteTimes == null || noteTimes.Count == 0)
        {
            Debug.LogError($"❌ No se encontraron notas en la pista {trackIndex}.");
        }
    }

    void Update()
    {
        // Sincroniza con el tiempo actual del AudioSource
        float currentTime = audioSource.time;

        // Comprueba si es hora de generar un nuevo obstáculo
        if (currentNoteIndex < noteTimes.Count && currentTime >= noteTimes[currentNoteIndex].startTime)
        {
            SpawnObstacle(); // Genera un obstáculo
            currentNoteIndex++; // Avanza a la siguiente nota
        }
    }

    void SpawnObstacle()
    {
        // Genera el obstáculo en una posición aleatoria
        float randomY = Random.Range(-4f, 4f); // Ajusta el rango según tu escena
        Vector3 spawnPosition = new Vector3(10f, randomY, 0f); 
        Vector3 spawnPosition2 = new Vector3(10f, -randomY, 0f);

        Instantiate(obstaclePrefab, spawnPosition, Quaternion.identity);
        Instantiate(healthPrefab, spawnPosition2, Quaternion.identity);
    }
}
