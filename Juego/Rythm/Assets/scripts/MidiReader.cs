using UnityEngine;
using Melanchall.DryWetMidi.Core;
using Melanchall.DryWetMidi.Interaction;
using System.Collections.Generic;
using System.IO; // Importar para usar MemoryStream

public class MidiReader : MonoBehaviour
{
    public TextAsset midiFile; // Arrastra tu archivo MIDI aquí
    private List<float> noteTimes = new List<float>();

    void Start()
    {
        // Convertir los bytes del archivo MIDI en un MemoryStream
        using (var stream = new MemoryStream(midiFile.bytes))
        {
            // Leer el archivo MIDI desde el stream
            MidiFile file = MidiFile.Read(stream);

            // Convertir las notas a tiempos musicales
            TempoMap tempoMap = file.GetTempoMap();
            var notes = file.GetNotes();

            foreach (var note in notes)
            {
                // Convertir el tiempo de la nota a segundos
                var timeInSeconds = TimeConverter.ConvertTo<MetricTimeSpan>(note.Time, tempoMap);
                float seconds = (float)timeInSeconds.TotalSeconds;
                noteTimes.Add(seconds);

                Debug.Log($"Nota {note.NoteNumber} en {seconds} segundos");
            }
        }
    }

    public List<float> GetNoteTimes()
    {
        return noteTimes;
    }
}
