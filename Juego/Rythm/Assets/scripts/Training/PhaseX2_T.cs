using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PhaseX2_T : PhaseBase
{
    public MidiReader2 midiReader;  // Referencia al MidiReader para obtener las notas
    public GameObject obstaclePrefab;  // Prefab de los obstáculos
    public GameObject healthPrefab;    // Prefab de la salud

    public GameObject verticalObstaclePrefab;  // Prefab del nuevo obstáculo (Vertical)

    public AudioSource audioSource;  // Arrastra aquí el AudioSource en el Inspector

    public List<int> tracksToUse;  // Pistas del MIDI que se usarán en esta fase
    public float phaseStartTime; // Tiempo en que la fase debe comenzar (en segundos)

    private List<float> noteTimes = new List<float>();  // Los tiempos de las notas ajustadas a la fase
    private List<float> noteDurations = new List<float>();  // Los tiempos de las notas ajustadas a la fase
    private List<List<float>> noteTimesPerTrack = new List<List<float>>();
    private List<List<float>> noteDurationsPerTrack = new List<List<float>>();
    private int currentNoteIndex1 = 0; // Índice de la nota actual en la fase
    private int currentNoteIndex2 = 0; // Índice de la nota actual en la fase
    private bool health=false;
    private float prevX=11110;
    private float timeOffset = 0f;

    public override void StartPhase()
    {
        noteTimesPerTrack.Clear();
        noteDurationsPerTrack.Clear();

        // 🔹 Calculamos el desfase actual (tiempo actual menos inicio de fase)
        timeOffset = audioSource.time - phaseStartTime;

        foreach (int trackIndex in tracksToUse)
        {
            List<float> trackNoteTimes = new List<float>();  
            List<float> trackNoteDurations = new List<float>();

            var notes = midiReader.GetNotesFromTrack(trackIndex);
            foreach (var note in notes)
            {
                if (note.startTime >= phaseStartTime)
                {
                    float relativeTime = note.startTime - phaseStartTime;

                    // 🔸 Agregar solo notas que aún no han pasado
                    if (relativeTime >= timeOffset)
                    {
                        trackNoteTimes.Add(relativeTime);
                        trackNoteDurations.Add(note.duration);
                    }
                }
            }

            noteTimesPerTrack.Add(trackNoteTimes);
            noteDurationsPerTrack.Add(trackNoteDurations);
        }

        currentNoteIndex1 = 0;
        currentNoteIndex2 = 0;
    }



    public override void EndPhase()
    {
        StopAllCoroutines(); // Detiene todos los spawners activos
        noteTimesPerTrack.Clear();
        noteDurationsPerTrack.Clear();
        currentNoteIndex1 = 0;
        currentNoteIndex2 = 0;
    }



    void Update()
    {
        float currentTime = audioSource.time - phaseStartTime;
        SpawnLongObstacle(currentTime);
        try{
        if (currentNoteIndex2 < noteTimesPerTrack[1].Count && currentTime >= noteTimesPerTrack[1][currentNoteIndex2])
        {
            SpawnObstacle();
            currentNoteIndex2++;
        }
        }
        catch{}
    }

    void SpawnLongObstacle(float Time){
        try{
        if (currentNoteIndex1 < noteTimesPerTrack[0].Count && Time >= noteTimesPerTrack[0][currentNoteIndex1])
        {
            float noteDuration = noteDurationsPerTrack[0][currentNoteIndex1]; // Duración de la nota
            float randomX = Random.Range(-8f, 8f); // Posición aleatoria
            if(Mathf.Abs(randomX - prevX) <= 2f){
                if(randomX > 0){
                    randomX -= 4f;
                    Debug.Log(randomX);

                }
                else{
                randomX += 4f;
                Debug.Log(randomX);      
            }
            }

            prevX=randomX;
            Debug.Log(prevX);
            StartCoroutine(HandleObstacleLifetime(noteDuration, randomX));

            currentNoteIndex1++;
        }
        }catch{}
    }

    void SpawnObstacle()
    {
        float randomY = Random.Range(-4f, 4f);
        Vector3 spawnPosition = new Vector3(10f, randomY, 0f);
        //Vector3 spawnPosition2 = new Vector3(10f, -randomY, 0f);
        if(health){

            Instantiate(healthPrefab, spawnPosition, Quaternion.identity);

        }
        else{

            Instantiate(obstaclePrefab, spawnPosition, Quaternion.identity);
        }
        health = !health;

    }
    IEnumerator HandleObstacleLifetime(float duration, float xPosition)
    {
        // Inicia la generación de obstáculos
        Coroutine spawningRoutine = StartCoroutine(SpawnObstacleRoutine(xPosition));

        // Espera a que termine la duración de la nota
        yield return new WaitForSeconds(duration);

        // Detiene la generación de obstáculos cuando la nota termina
        StopCoroutine(spawningRoutine);
    }

    IEnumerator SpawnObstacleRoutine(float xPosition)
    {
        float interval = 0.01f;

        while (true) // Se ejecuta continuamente hasta que lo detengamos
        {
            if (!isActiveAndEnabled) 
            {
                yield break; // Se detiene si el objeto está desactivado
            }

            Vector3 spawnPosition = new Vector3(xPosition, -6f, 0f);
            Instantiate(verticalObstaclePrefab, spawnPosition, Quaternion.identity);

            yield return new WaitForSeconds(interval);
        }
    }


}

