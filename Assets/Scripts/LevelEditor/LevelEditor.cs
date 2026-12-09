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
using UnityEngine.UIElements;
using UnityEditor.UIElements;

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

    // private void OnGUI()
    // {
    //     conductorController = GameObject.Find("Conductor").GetComponent<ConductorController>();

    //     GUILayout.BeginVertical();
    //     GUILayout.Label("Upload Song MIDI Files");
    //     if (GUILayout.Button("Upload")) GetFileData();
    //     GUILayout.EndVertical();

    //     GUILayout.Space(15);

    //     // GUILayout.BeginVertical();
    //     // // show all file names and then remove button beside it after uploading
    //     // GUILayout.Label("Uploaded Files");
    //     // foreach (string pathName in filePaths)
    //     // {
    //     //     GUILayout.BeginHorizontal();
    //     //     GUILayout.Label(pathName);
    //     //     if (GUILayout.Button("Remove")) filePaths.Remove(pathName);
    //     //     GUILayout.EndHorizontal();
    //     // }
    //     // GUILayout.EndVertical();
    //     GUILayout.BeginVertical();
    //     EditorGUI.DrawRect(new Rect(0, 0, 30, 30), Color.green);
    //     GUILayout.EndVertical();
    // }

    private void CreateGUI()
    {
        CreateToolbar();

        // Button uploadBtn = new Button();
        // uploadBtn.text = "Upload Files";
        // rootVisualElement.Add(uploadBtn);
    }

    private void CreateToolbar()
    {
        var toolbar = new Toolbar
        {
            style =
            {
                flexDirection = FlexDirection.Row,
                justifyContent = Justify.SpaceEvenly,
            }
        };

        VisualElement fileExportContainer = new VisualElement();
        fileExportContainer.style.flexDirection = FlexDirection.Row;

        var exportFileNameField = new TextField() { label = "File Name", multiline = false, maxLength = 100 , value = "NewLevel.json"};
        var exportFileBtn = new ToolbarButton(() => Debug.Log($"exporting...{exportFileNameField.value}")) { text = "Export NoteData" };
        fileExportContainer.Add(exportFileNameField);
        fileExportContainer.Add(exportFileBtn);
        toolbar.Add(fileExportContainer);

        /////////////

        VisualElement songPlayerContainer = new VisualElement
        {
            style =
            {
                flexDirection = FlexDirection.Row,
                justifyContent = Justify.Center,
                alignContent = Align.Center,
                // minWidth = 500
            }
        };
        
        var timeStamp = new Label() { text = "0:00"};
        var songProgress = new Slider
        {
            style =
            {
                marginLeft = 10f,
                marginRight = 10f,
                minWidth = 200
            }
        };
        var playBtn = new ToolbarButton() { text = "Start" };
        var stopBtn = new ToolbarButton() { text = "Stop " };
        
        List<VisualElement> songPlayerElements = new List<VisualElement> { timeStamp, songProgress, playBtn, stopBtn };
        foreach(var ele in songPlayerElements) { songPlayerContainer.Add(ele); }
        toolbar.Add(songPlayerContainer);
        
        ////////////

        var uploadBtn = new ToolbarButton(GetMidiData) { text = "Upload MIDI Folder"};
        toolbar.Add(uploadBtn);

        rootVisualElement.Add(toolbar);
    }

    private void GetMidiData()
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
        ParseMidiData(combinedMidiFile);
        Debug.Log($"NoteList length: {noteList.noteList.Count}");
        // SaveLevelData();
    }

    private void ParseMidiData(MidiFile midiFile)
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