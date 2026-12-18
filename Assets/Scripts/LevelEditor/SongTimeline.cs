using System.IO;
using UnityEngine;
using UnityEditor;
using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using UnityEngine.UIElements;
using UnityEditor.UIElements;
using Melanchall.DryWetMidi.Interaction;

public class SongTimeline
{
    public int bpm;
    public int timeSignature;
    public int measures;
    public int lineGap;
    public int tracks = 1;

    // Match the width to what GenerateVisualContent draws
    public float timelineWidth;
    public VisualElement timelineLayout;

    public SongTimeline(int _bpm, int _timeSig, int _measures, int _lineGap)
    {
        bpm = _bpm;
        timeSignature = _timeSig;
        measures = _measures;
        lineGap = _lineGap;
        timelineWidth = measures * timeSignature * lineGap + 2;
    }

    public VisualElement GenerateTimeline()
    {
        var songTimelineContainer = new ScrollView
        {
            style =
            {
                maxHeight = 300,
                backgroundColor = Color.black,
                marginTop = 10,
                marginBottom = 10,
            },
            mode = ScrollViewMode.Vertical,
        };

        timelineLayout = new VisualElement
        {
            style =
            {
                flexShrink = 0,
                height = Length.Percent(100),
                width = timelineWidth
            },
        };

        timelineLayout.generateVisualContent += GenerateVisualContent;
        timelineLayout.Add(GenerateButtons());

        List<VisualElement> timelineElements = new List<VisualElement> { timelineLayout };
        foreach (VisualElement ele in timelineElements) { songTimelineContainer.Add(ele); }

        return songTimelineContainer;
    }

    public void SetMeasuresAndTracks(int _measures, int _tracks)
    {
        measures = _measures;
        tracks = _tracks;
        timelineWidth = measures * timeSignature * lineGap + 2;

        timelineLayout.style.width = timelineWidth;
        timelineLayout.Clear();
        timelineLayout.Add(GenerateButtons());
        timelineLayout.MarkDirtyRepaint();
    }

    private VisualElement GenerateButtons()
    {
        VisualElement grid = new VisualElement
        {
            style =
            {
                width = Length.Percent(100),
                height = Length.Percent(100),
                flexDirection = FlexDirection.Row,
                flexWrap = Wrap.Wrap
            }
        };

        for (int i = 0; i < measures * timeSignature * tracks; i++)
        {
            int beatsPerTrack = measures * timeSignature;
            int track = i / beatsPerTrack;
            int measure = i % beatsPerTrack / timeSignature;
            int beat = i % beatsPerTrack % timeSignature;

            var btn = new Button
            {
                name = $"btn_{track}.{measure}.{beat}",
                style =
                {
                    width = lineGap,
                    height = 25,
                    marginLeft = 0,
                    marginRight = 0,
                    marginTop = 0,
                    marginBottom = 0,
                    backgroundColor = StyleKeyword.None,
                    borderTopColor = StyleKeyword.None,
                    borderRightColor = StyleKeyword.None,
                    borderBottomColor = StyleKeyword.None,
                    borderLeftColor = StyleKeyword.None
                }
            };
            // btn.clicked += () => ToggleActive(btn);
            grid.Add(btn);
        }

        return grid;
    }

    public void ToggleActive(Button btn)
    {
        if (btn.style.backgroundColor != Color.blue)
        {
            btn.style.backgroundColor = Color.blue;
            btn.style.borderTopColor = Color.white;
            btn.style.borderRightColor = Color.white;
            btn.style.borderBottomColor = Color.white;
            btn.style.borderLeftColor = Color.white;
        }
    }

    public void GenerateVisualContent(MeshGenerationContext context)
    {
        // draws vertical lines
        var painter = context.painter2D;
        painter.lineWidth = 2; // if this changes, so does button border width

        Vector2 strokeOrigin = new Vector2(0, 0);
        Vector2 strokeTarget = new Vector2(0, tracks * 25);

        for (int i = 0; i < measures; i++)
        {
            painter.strokeColor = Color.white;

            painter.BeginPath();
            painter.MoveTo(strokeOrigin);
            painter.LineTo(strokeTarget);
            painter.Stroke();

            strokeOrigin = new Vector2(strokeOrigin.x + lineGap, strokeOrigin.y);
            strokeTarget = new Vector2(strokeTarget.x + lineGap, strokeTarget.y);

            for (int j = 0; j < 3; j++)
            {
                painter.strokeColor = Color.gray;
                painter.BeginPath();
                painter.MoveTo(strokeOrigin);
                painter.LineTo(strokeTarget);
                painter.Stroke();

                strokeOrigin = new Vector2(strokeOrigin.x + lineGap, strokeOrigin.y);
                strokeTarget = new Vector2(strokeTarget.x + lineGap, strokeTarget.y);
            }
        }

        painter.strokeColor = Color.white;

        painter.BeginPath();
        painter.MoveTo(strokeOrigin);
        painter.LineTo(strokeTarget);
        painter.Stroke();

        strokeOrigin = new Vector2(strokeOrigin.x + lineGap, strokeOrigin.y);
        strokeTarget = new Vector2(strokeTarget.x + lineGap, strokeTarget.y);

        ////////
        // draw horizontal lines
        strokeOrigin = new Vector2(0, 0);
        strokeTarget = new Vector2(context.visualElement.contentRect.width, 0);

        for (int i = 0; i < tracks + 1; i++)
        {
            painter.BeginPath();
            painter.MoveTo(strokeOrigin);
            painter.LineTo(strokeTarget);
            painter.Stroke();

            strokeOrigin = new Vector2(0, strokeOrigin.y + 25);
            strokeTarget = new Vector2(context.visualElement.contentRect.width, strokeTarget.y + 25);
        }
    }

    public void HandleSongMidiData(List<Note> mNotes, TempoMap tempoMap)
    {
        List<int> trackIds = new List<int>();
        for (int i = 0; i < mNotes.Count; i++)
        {
            var note = mNotes[i];
            var track = note.NoteNumber;

            if (!trackIds.Contains(track)) trackIds.Add(track);
            BarBeatTicksTimeSpan noteTimeBBT = note.TimeAs<BarBeatTicksTimeSpan>(tempoMap);

            Button btn = timelineLayout.Query<Button>($"btn_{trackIds.IndexOf(track)}.{noteTimeBBT.Bars}.{noteTimeBBT.Beats}");

            //temp
            string buttonName = $"btn_{trackIds.IndexOf(track)}.{noteTimeBBT.Bars}.{noteTimeBBT.Beats}";
            Button btn1 = timelineLayout.Q<Button>(buttonName);

            Debug.Log($"note={note.NoteNumber}, bar={noteTimeBBT.Bars}, beat={noteTimeBBT.Beats}, lookup={buttonName}, found={btn1 != null}");
            Debug.Assert(btn1 != null, $"No timeline button named {buttonName}");
            ////

            ToggleActive(btn);
        }
    }
}