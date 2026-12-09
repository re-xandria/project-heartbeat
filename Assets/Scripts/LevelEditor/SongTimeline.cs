using System.IO;
using UnityEngine;
using UnityEditor;
using System;
using System.Linq;
using System.Text;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UIElements;
using UnityEditor.UIElements;

public class SongTimeline
{
    public static VisualElement GenerateTimeline()
    {
        var songTimelineContainer = new ScrollView
        {
            style =
            {
                height = 300,
                backgroundColor = Color.gray 
            }
        };

        return songTimelineContainer;
    }
}