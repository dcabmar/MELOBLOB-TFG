using UnityEngine;
using Melanchall.DryWetMidi.Core;
using Melanchall.DryWetMidi.Interaction;
using System.Collections.Generic;
using System.IO;

public class MidiReader2 : MonoBehaviour
{
    public TextAsset midiFile; // Archivo MIDI en Unity
    private List<List<NoteData>> trackNotes = new List<List<NoteData>>(); // Notas separadas por pista

    void Awake()
    {
        LoadMidiFile();
    }

    void LoadMidiFile()
    {
        if (midiFile == null)
        {
            Debug.LogError("No se ha asignado un archivo MIDI.");
            return;
        }

        using (var stream = new MemoryStream(midiFile.bytes))
        {
            MidiFile file = MidiFile.Read(stream);
            TempoMap tempoMap = file.GetTempoMap();
            trackNotes.Clear();

            foreach (var trackChunk in file.GetTrackChunks()) // Iterar sobre pistas
            {
                List<NoteData> notesInTrack = new List<NoteData>();

                var notes = trackChunk.GetNotes();
                foreach (var note in notes)
                {
                    // ✅ Conversión correcta sin errores de sobrecarga
                    var metricTimeSpan = note.TimeAs<MetricTimeSpan>(tempoMap);
                    float startTimeSeconds = (float)metricTimeSpan.TotalSeconds;

                    var durationMetric = note.LengthAs<MetricTimeSpan>(tempoMap);
                    float durationSeconds = (float)durationMetric.TotalSeconds;

                    notesInTrack.Add(new NoteData(note.NoteNumber, startTimeSeconds, durationSeconds));
                }

                trackNotes.Add(notesInTrack);
            }
        }

        Debug.Log($"✅ MIDI Cargado: {trackNotes.Count} pistas encontradas.");
    }

    // Método para obtener las notas de una pista específica
    public List<NoteData> GetNotesFromTrack(int trackIndex)
    {
        Debug.Log($" Accediendo a pista {trackIndex} de {trackNotes.Count} pistas disponibles.");

        if (trackIndex < 0 || trackIndex >= trackNotes.Count)
        {
            Debug.LogError(" Índice de pista fuera de rango.");
            return new List<NoteData>();
        }
        return trackNotes[trackIndex];
    }

    public int GetTotalTracks()
    {
        return trackNotes.Count;
    }

    
}



// Estructura para almacenar la información de cada nota
public struct NoteData
    {
        public int noteNumber;
        public float startTime;
        public float duration;

        public NoteData(int noteNumber, float startTime, float duration)
        {
            this.noteNumber = noteNumber;
            this.startTime = startTime;
            this.duration = duration;
        }
    }


