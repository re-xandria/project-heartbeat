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

public class LevelTimeline
{

    const int bpm = 0;
    const int timeSignature = 4;
    const int measures = 15; // default, calculate total measures when song is imported then padd with a few on each side
    const int lineGap = 25;


    // Match the width to what GenerateVisualContent draws
    static float TimelineWidth() => measures * timeSignature * lineGap + 2;

    public static VisualElement GenerateTimeline()
    {

        var timelineContainer = new ScrollView
        {
            style =
            {
                flexGrow = 1,
                paddingLeft = 50,
                paddingRight = 50
            },
            mode = ScrollViewMode.Horizontal,
            horizontalScrollerVisibility = ScrollerVisibility.AlwaysVisible
        };


        VisualElement timelineLayout = new VisualElement
        {
            style =
            {
                flexShrink = 0,
                height = Length.Percent(100),
                width = TimelineWidth()
            },
        };
        timelineLayout.generateVisualContent += GenerateVisualContent;
        timelineLayout.Add(GenerateButtons());

        List<VisualElement> timelineElements = new List<VisualElement> { timelineLayout };
        foreach (VisualElement ele in timelineElements) { timelineContainer.Add(ele); }
        return timelineContainer;
    }

    private static VisualElement GenerateButtons()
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

        for (int i = 0; i < measures * timeSignature * 4; i++)
        {
            var btn = new Button
            {
                style =
                {
                    width = lineGap,
                    height = Length.Percent(25),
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
            btn.clicked += () => ToggleActive(btn);
            grid.Add(btn);
        }

        return grid;
    }

    private static void ToggleActive(Button btn)
    {
        if (btn.style.backgroundColor != Color.blue)
        {
            btn.style.backgroundColor = Color.blue;
            btn.style.borderTopColor = Color.white;
            btn.style.borderRightColor = Color.white;
            btn.style.borderBottomColor = Color.white;
            btn.style.borderLeftColor = Color.white;
        }
        else
        {
            btn.style.backgroundColor = StyleKeyword.None;
            btn.style.borderTopColor = StyleKeyword.None;
            btn.style.borderRightColor = StyleKeyword.None;
            btn.style.borderBottomColor = StyleKeyword.None;
            btn.style.borderLeftColor = StyleKeyword.None;
        }

    }

    private static void GenerateVisualContent(MeshGenerationContext context)
    {
        // draws vertical lines
        var painter = context.painter2D;
        painter.strokeColor = Color.black;
        painter.lineWidth = 2; // if this changes, so does button border width

        Vector2 strokeOrigin = new Vector2(0, 0);
        Vector2 strokeTarget = new Vector2(0, 1000);

        for (int i = 0; i < 15; i++)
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

        for (int i = 0; i < 5; i++)
        {
            painter.BeginPath();
            painter.MoveTo(strokeOrigin);
            painter.LineTo(strokeTarget);
            painter.Stroke();

            strokeOrigin = new Vector2(0, strokeOrigin.y + context.visualElement.contentRect.height * .25f);
            strokeTarget = new Vector2(context.visualElement.contentRect.width, strokeTarget.y + context.visualElement.contentRect.height * .25f);
        }
    }
}