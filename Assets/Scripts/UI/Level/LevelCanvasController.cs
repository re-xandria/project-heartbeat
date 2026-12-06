using UnityEngine;
using UnityEngine.UIElements;
using Painter2DExample;

public class LevelCanvasController : ScreenBase
{
    private ScoreManager scoreManager;
    public ConductorController conductorController;

    protected override void OnEnable()
    {
        base.OnEnable();
        scoreManager = GameObject.Find("ScoreManager").GetComponent<ScoreManager>();
        VisualElement root = uiDocument.rootVisualElement;

        HandleScore();
        HandleStreak();
        HandleHitRating();
        HandleTime(root);

        // only use this for non-gameplay visuals, its easier to use the canvas
        // export other icons as pngs and place over the canvas elements, rewire the other elements
    }
    
    // find the elements and add event listener to scoremanager
    private void HandleScore()
    {
        scoreManager.scoreElement = Headings4["000000"];
    }

    private void HandleStreak()
    {
        scoreManager.streakElement = Headings5["1.xxx"];
    }
    
    private void HandleHitRating()
    {
        scoreManager.hitRatingElement = Headings3["Perfect!"];
        scoreManager.hitRatingElement.text = ""; 
    }

    private void HandleTime(VisualElement root) {
        //create a timer element
        // add it to the screen and position it
        //wire the song time to the timer progress
        // Avoid adding a duplicate if OnEnable runs again
        if (root.Q<Timer>() != null) return;

        // TimerProgress finds this element by name and drives its progress
        Timer timer = new Timer { name = "timer" };
        root.Add(timer);
    }
}