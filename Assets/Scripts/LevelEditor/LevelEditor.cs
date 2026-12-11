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
using System.Collections.Generic;
using UnityEngine.UIElements;
using UnityEditor.UIElements;

public class LevelEditor : EditorWindow
{
    private ConductorController conductorController;
    private NoteList noteList;
    private List<string> filePaths;

    private LevelTimeline levelTimeline = new LevelTimeline(bpm, timeSignature, 15, lineGap);
    private SongTimeline songTimeline = new SongTimeline(bpm, timeSignature, 15, lineGap); 

    const int bpm = 120;
    const int timeSignature = 4;
    int measures = 15; // default, calculate total measures when song is imported
    const int lineGap = 25;

    // Match the width to what GenerateVisualContent draws in the timelines
    float TimelineWidth() => measures * timeSignature * lineGap + 2;

    [MenuItem("Window/Level Editor")]
    public static void GetWindow()
    {
        GetWindow<LevelEditor>("Level Editor"); // Change this to update window title
    }

    private void CreateGUI()
    {
        CreateToolbar();

        var editorContainer= new ScrollView
        {
            style =
            {
                paddingLeft = 50,
                paddingRight = 50,
                height = Length.Percent(100),
            },
            mode = ScrollViewMode.Horizontal,
        };

        var editorLayout = new VisualElement
        {
            style =
            {
                flexDirection = FlexDirection.Column,
                // width = TimelineWidth()
            }
        };

        editorLayout.Add(songTimeline.GenerateTimeline());
        editorLayout.Add(levelTimeline.GenerateTimeline());
        editorContainer.Add(editorLayout);
        rootVisualElement.Add(editorContainer);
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
                width = Length.Percent(33)
            }
        };
        
        var timeStamp = new Label() { text = "0:00"};
        var songProgress = new ProgressBar
        {
            style =
            {
                marginLeft = 10f,
                marginRight = 10f,
                width = Length.Percent(33)
            },
            lowValue = 0f,
            highValue = 100f, 
            value = 50f
        };
        var playBtn = new ToolbarButton() { text = "Play" };
        var pauseBtn = new ToolbarButton() { text = "Pause " };
        
        List<VisualElement> songPlayerElements = new List<VisualElement> { timeStamp, songProgress, playBtn, pauseBtn };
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
        Debug.Log("MIDI files merged.");

        measures = (int)combinedMidiFile.GetDuration<BarBeatTicksTimeSpan>().Bars + 1;
        int tracks = (int)combinedMidiFile.GetTrackChunks().ToArray().Length; // we need to generate tracks based on distinct pitches
        
        songTimeline.SetMeasuresAndTracks(measures, tracks);
        levelTimeline.SetMeasures(measures);

        DisplaySongData(combinedMidiFile);
        Debug.Log("Rendering merged file in song timeline");

        // ParseMidiData(combinedMidiFile);
        // Debug.Log($"NoteList length: {noteList.noteList.Count}");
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

    private void DisplaySongData(MidiFile mergedFile)
    {
        // extract the file data and send a list to song timeline's function
        List<Note> midiNotes = new List<Note>();
        foreach(var n in mergedFile.GetNotes()) { midiNotes.Add(n); }

        // create handler function in song timeline for the data
        songTimeline.HandleSongMidiData(midiNotes, mergedFile.GetTempoMap());
    } 
}