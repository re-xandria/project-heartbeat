using UnityEngine;

public class SongPlayer
{
    // use this to create the hidden audio source
    // write any functions that control the song player elements here, then call them in level editor

    public AudioSource audioPlayer;

    public SongPlayer(AudioClip _clip)
    {
        UnityEngine.Object.DestroyImmediate(GameObject.Find("songAudio"));  // can only use Destroy if class was monobehaviour
        GameObject audioPlayerObj = new GameObject("songAudio");
        audioPlayer = audioPlayerObj.AddComponent<AudioSource>();
        audioPlayer.clip = _clip;
    }

    public void StartSong()
    {
        audioPlayer.Play();
    }

    public void PauseSong()
    {
        audioPlayer.Pause();
    }

    public void UpdateSongTimeStamp()
    {
        // pause the music when mouse down event is captured
        audioPlayer.Pause();
    }
}