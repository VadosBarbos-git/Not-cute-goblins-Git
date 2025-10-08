
using System.Collections.Generic;
using System.Runtime.ExceptionServices;
using UnityEngine;

class SquadeWarriorAi : SquadAi
{
    public override void MoveToPoint(Vector2 point)
    {
        VoiceSound(13);
        base.MoveToPoint(point);
    }
    public override void MoveToPointOneByOneIFYouCantAttack(Vector2 point)
    {
        VoiceSound(100);
        base.MoveToPointOneByOneIFYouCantAttack(point);
    }
    private void VoiceSound(float chance)
    {
        if (MainAudio == null)
        {
            MainAudio = GameObject.FindGameObjectWithTag("MainAudioController").GetComponent<MainAudioController>();
        }
        if (MyAudio == null)
        {
            MyAudio = GetComponent<AudioSource>();
        }
        if (!MainAudioController.PlayEfects) return;
        List<AudioClip> CurentVoises = MainAudio.VoiceWarrior;
        if (CurentVoises.Count > 0 && Random.Range(1, chance) < 10)
        {
            int index = Random.Range(0, CurentVoises.Count);
            MyAudio.PlayOneShot(CurentVoises[index]);
        }
    }
}

