using UnityEngine;
using UnityEngine.Audio;
public class Volume : MonoBehaviour
{
    public AudioMixer audioMixer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void SetVolume(float volume)
    {
        //sets the volume of the audiomixer to the value of the slider
        audioMixer.SetFloat("volume", volume);
    }
}
