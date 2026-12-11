using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class JukeBox : MonoBehaviour
{
    public AudioClip[] tracks; //different tracks
    private AudioSource audioSource;
    private int currentTrack = 0;

    void Start()
    {
        //gets the audio component at the start of the scene
        audioSource = GetComponent<AudioSource>();
    }

    public void ChangeMusic()
    {
        //debug line for changing the track
        print("TrackChanged");
        // of tje tracks lenght is 0 return
        if (tracks.Length == 0) return;
        //the audio source clip is the track at indext currenttrack 
        audioSource.clip = tracks[currentTrack];
        //play track
        audioSource.Play();
        // add one to the index/int of current track
        currentTrack++;
        //of the currenttrack exceeds the length of the list set it to 0
        if (currentTrack >= tracks.Length)
        currentTrack = 0; //loops back
    }
}