using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class MainAudioController : MonoBehaviour
{
    public static bool PlayMusic = true;
    public static bool PlayEfects = true;
    [Header("Setings")]
    [Range(0, 0.1f)]
    public float VolumeMusic = 0.05f;
    [Range(0, 0.1f)]
    public float VolumeEfects = 0.05f;
    [Range(0, 0.6f)]
    public float VolumeVoice = 0.2f;


    [Header("Voices")]
    public List<AudioClip> VoicePawn = new();
    public List<AudioClip> VoiceArcher = new();
    public List<AudioClip> VoiceWarrior = new();
    public List<AudioClip> VoiceGoblins = new();
    [Header("AttackClips")]
    public List<AudioClip> AttackSword = new();
    public List<AudioClip> AttackArrow = new();
    public List<AudioClip> AttackTNT = new();
    public List<AudioClip> AttackTorch = new();
    [Header("AmunitionClips")]
    public List<AudioClip> ArrowDamage = new();
    public List<AudioClip> TNTExplosion = new();
    [Header("HitClips")]
    public List<AudioClip> HitPeople = new();
    public List<AudioClip> HitGoblins = new();
    [Header("BurnClips")]
    public List<AudioClip> Burn = new();
    [Header("MainSounds")]
    public List<AudioClip> SoundsTracks = new();

    private AudioSource _Audio;
    private Dictionary<AudioSource, bool> AllAudioSource = new();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        VolumeMusic = Settings.VolumeMusic;
        _Audio = GetComponent<AudioSource>();
        if (PlayMusic)
        {
            int index = Random.Range(0, SoundsTracks.Count);
            _Audio.PlayOneShot(SoundsTracks[index]);
        }
        setindValueSounds();
    }
    public void RegisterAudioSource(AudioSource audio, bool thisIsVoice)
    {
        if (!AllAudioSource.ContainsKey(audio))
            AllAudioSource.Add(audio, thisIsVoice);
    }
    private void setindValueSounds()
    {
        _Audio.volume = VolumeMusic;
        foreach (var item in AllAudioSource)
        {
            if (item.Value)
            {
                item.Key.volume = VolumeVoice;
            }
            else
            {
                item.Key.volume = VolumeEfects;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {

    }
}
