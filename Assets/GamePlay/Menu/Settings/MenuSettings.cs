using UnityEngine;
using UnityEngine.UI;

public class MenuSettings : MonoBehaviour
{
    public Slider MusicSlider;
    public AudioSource Audio;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Applay()
    {
        Settings.VolumeMusic = MusicSlider.value;
        Audio.volume = MusicSlider.value;
    }
    private void OnEnable()
    {
        MusicSlider.value = Settings.VolumeMusic;
    }
    private void OnDisable()
    {
        Settings.VolumeMusic = MusicSlider.value;
        if (Audio != null)
            Audio.volume = Settings.VolumeMusic;
    }


}
