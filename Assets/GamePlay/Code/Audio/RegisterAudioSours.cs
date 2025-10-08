using UnityEngine;

public class RegisterAudioSours : MonoBehaviour
{
    private AudioSource Audio;
    private MainAudioController MainAudio;
    public bool ThisIsVoise = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        Register();
    }
    private void OnEnable()
    {
        Register();
        regulateVolume();
    }
    private void Register()
    {
        MainAudio = GameObject.FindGameObjectWithTag("MainAudioController").GetComponent<MainAudioController>();
        Audio = GetComponent<AudioSource>();
        MainAudio.RegisterAudioSource(Audio, ThisIsVoise);
    }
    private void regulateVolume()
    {
        if (MainAudio != null)
        {
            if (ThisIsVoise)
            {
                Audio.volume = MainAudio.VolumeVoice;
            }
            else
            {
                Audio.volume = MainAudio.VolumeEfects; 
            }
        }
    }

}
