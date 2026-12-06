using Unity.Collections;
using UnityEngine;
using UnityEngine.UIElements;

namespace Painter2DExample
{

    // An element that displays progress inside a partially filled circle
    [UxmlElement]
    public partial class Timer : VisualElement
    {
        // These are USS class names for the control overall and the label.
        public static readonly string ussClassName = "timer";
        // public static readonly string ussLabelClassName = "timerLabel";

        // These objects allow C# code to access custom USS properties.
        static CustomStyleProperty<Color> s_TrackColor = new CustomStyleProperty<Color>("--track-color");
        static CustomStyleProperty<Color> s_TimerColor = new CustomStyleProperty<Color>("--timer-color");

        Color m_TrackColor = Color.gray;
        Color m_TimerColor = Color.red;

        // This is the label that displays the percentage.
        Label m_Label;

        // This is the number that the Label displays as a percentage.
        float m_Progress;

        // A value between 0 and 100
        [UxmlAttribute]
        public float progress
        {
            // The progress property is exposed in C#.
            get => m_Progress;
            set
            {
                // Whenever the progress property changes, MarkDirtyRepaint() is named. This causes a call to the
                // generateVisualContents callback.
                m_Progress = value;
                // m_Label.text = $"{Mathf.Clamp(Mathf.Round(value), 0, 100)}";
                MarkDirtyRepaint();
            }
        }

        // This default constructor is RadialProgress's only constructor.
        public Timer()
        {
            // Create a Label, add a USS class name, and add it to this visual tree.
            // m_Label = new Label();
            // m_Label.AddToClassList(ussLabelClassName);
            // Add(m_Label);

            // Add the USS class name for the overall control.
            AddToClassList(ussClassName);

            // Register a callback after custom style resolution.
            RegisterCallback<CustomStyleResolvedEvent>(evt => CustomStylesResolved(evt));

            // Register a callback to generate the visual content of the control.
            generateVisualContent += GenerateVisualContent;

            progress = 0.0f;
        }

        static void CustomStylesResolved(CustomStyleResolvedEvent evt)
        {
            Timer element = (Timer)evt.currentTarget;
            element.UpdateCustomStyles();
        }

        // After the custom colors are resolved, this method uses them to color the meshes and (if necessary) repaint
        // the control.
        void UpdateCustomStyles()
        {
            // Use temporaries: TryGetValue writes default (transparent) to its out param when
            // the property is missing, which would otherwise wipe the fallback colors.
            bool repaint = false;
            if (customStyle.TryGetValue(s_TimerColor, out Color timerColor))
            {
                m_TimerColor = timerColor;
                repaint = true;
            }

            if (customStyle.TryGetValue(s_TrackColor, out Color trackColor))
            {
                m_TrackColor = trackColor;
                repaint = true;
            }

            if (repaint)
                MarkDirtyRepaint();
        }

        void GenerateVisualContent(MeshGenerationContext context)
        {
            float width = contentRect.width;
            float height = contentRect.height;

            var painter = context.painter2D;
            painter.lineWidth = 15.0f;
            painter.lineCap = LineCap.Butt;
            painter.fillColor = new Color32(13, 112, 125, 204);

            // Draw the track
            painter.strokeColor = m_TrackColor;
            painter.BeginPath();
            painter.Arc(new Vector2(width * 0.5f, height * 0.5f), width * 0.5f, 0.0f, 360.0f);
            painter.Fill();
            painter.Stroke();

            // Draw the progress
            painter.strokeColor = m_TimerColor;
            painter.BeginPath();
            painter.Arc(new Vector2(width * 0.5f, height * 0.5f), width * 0.5f, -90.0f, 360.0f * (progress / 100.0f) - 90.0f);
            painter.Stroke();
        }
    }
}

