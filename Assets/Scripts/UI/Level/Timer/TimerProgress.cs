using Painter2DExample;
using UnityEngine;
using UnityEngine.UIElements;

// Drives the Timer element's progress from the song position.
// Put this on the same GameObject as the level's UIDocument.
[RequireComponent(typeof(UIDocument))]
public class TimerProgress : MonoBehaviour
{
    public ConductorController conductorController;

    UIDocument m_document;
    Timer m_timer;

    void OnEnable()
    {
        m_document = GetComponent<UIDocument>();
        if (conductorController == null)
            conductorController = ConductorController.Instance;
    }

    void Update()
    {
        // The Timer is added by LevelCanvasController.OnEnable, which may run after ours,
        // and rootVisualElement is rebuilt if the UIDocument reloads, so look it up lazily.
        if (m_timer == null || m_timer.panel == null)
        {
            m_timer = m_document.rootVisualElement?.Q<Timer>("timer");
            if (m_timer == null) return;
        }

        if (conductorController == null || conductorController.musicSource == null
            || conductorController.musicSource.clip == null)
            return;

        // progress is 0–100
        float length = conductorController.musicSource.clip.length;
        m_timer.progress = Mathf.Clamp01(conductorController.songPosition / length) * 100f;
    }
}
