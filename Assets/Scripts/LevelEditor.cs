using System.IO;
using UnityEngine;
using UnityEditor;
using System;
using System.Linq;
using System.Text;
using Melanchall.DryWetMidi.Common;
using Melanchall.DryWetMidi.Composing;
using Melanchall.DryWetMidi.Core;
using Melanchall.DryWetMidi.Tools;
using Melanchall.DryWetMidi.Interaction;
using Melanchall.DryWetMidi.Multimedia;
using Melanchall.DryWetMidi.Standards;
using UnityEngine;
using System.Collections.Generic;

public class LevelEditor : EditorWindow
{
    private ConductorController conductorController;
    private NoteList noteList;
    private List<string> filePaths;

    [MenuItem("Window/Level Editor")]
    public static void GetWindow()
    {
        GetWindow<LevelEditor>("Level Editor"); // Change this to update window title
    }

    private void OnGUI()
    {
        conductorController = GameObject.Find("Conductor").GetComponent<ConductorController>();

        GUILayout.BeginVertical();
        GUILayout.Label("Upload Song MIDI Files");
        if (GUILayout.Button("Upload")) GetFileData();
        GUILayout.EndVertical();

        GUILayout.Space(15);

        GUILayout.BeginVertical();
        // show all file names and then remove button beside it after uploading
        GUILayout.Label("Uploaded Files");
        foreach (string pathName in filePaths)
        {
            GUILayout.BeginHorizontal();
            GUILayout.Label(pathName);
            if (GUILayout.Button("Remove")) filePaths.Remove(pathName);
            GUILayout.EndHorizontal();
        }
        GUILayout.EndVertical();

    }

    private void GetFileData()
    {
        string folderPath = EditorUtility.OpenFolderPanel("MIDI File Upload", "", "mid");
        filePaths = Directory.GetFiles(folderPath).ToList();
        var midiFiles = new List<MidiFile>();

        foreach (string filePath in filePaths)
        {
            if (filePath.Length > 0)
            {
                Debug.Log($"Path name to midi folder: {filePath}");
                midiFiles.Add(MidiFile.Read(filePath));
            }
        }

        MidiFile combinedMidiFile = midiFiles.MergeSimultaneously();
        ParseFileData(combinedMidiFile);
        SaveLevelData();
    }

    private void ParseFileData(MidiFile midiFile)
    {
        var tempoMap = midiFile.GetTempoMap();
        int noteIdNum = 0;

        foreach (var note in midiFile.GetNotes())
        {
            var time = note.TimeAs<MetricTimeSpan>(tempoMap).TotalSeconds;
            var length = note.LengthAs<MetricTimeSpan>(tempoMap).TotalSeconds;

            NoteData ndata = new NoteData(
                NoteData.BUTTONTYPE.One, // update this later
                noteIdNum,
                ConvertToBeats(time),
                ConvertToBeats(length)
            );

            Debug.Log($"{note} with time {ndata.timeStamp} and length {ndata.holdTime}");
            noteList.noteList.Add(ndata);

            noteIdNum++;
        }
    }

    // later adapt this so we can dynamically enter the file name to save level data
    private void SaveLevelData()
    {
        string filePath = Path.Combine(Application.dataPath, $"Scripts/LevelData/RecordedLevel.json");
        string noteJson = JsonUtility.ToJson(noteList, true); // 2nd arg to format json nicely
        Debug.Log(noteJson);
        File.WriteAllText(filePath, noteJson);
    }

    private float ConvertToBeats(double timeInSec)
    {
        return (float)timeInSec / conductorController.secPerBeat;
    }
}