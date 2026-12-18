using System.Collections.Generic;
using System.Linq;                // Required for .Where() and .ToList()

using UnityEngine;

public class NoteController : MonoBehaviour
{
    public LevelManager levelManager;

    public bool legacyNotebehavior;

    public Transform laneButton;
    public NoteData ndata;

    public void InitializeLane(NoteData noteData, Transform buttonTransform)
    {
        ndata = noteData;
        laneButton = buttonTransform;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // levelManager = GameObject.Find("LevelManagerPrefab(Clone)").GetComponent<LevelManager>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnCollisionEnter2D(Collision2D button)
    {
        ButtonController collidedButton = button.collider.GetComponentInParent<ButtonController>();
        if (!collidedButton) return;

        ndata.isColliding = true;
        Debug.Log($"ndata: {ndata.noteId} isColliding {ndata.isColliding}");
    }

}
