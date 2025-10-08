
using System.Collections.Generic;
using UnityEngine;

class PawnSquadeAi : SquadAi
{
    public override void MoveToPoint(Vector2 point)
    {
        VoiceSound(12);
        for (int i = 0; i < _AiUnits.Count; i++)
        {
            if (_AiUnits[i] is AiPawn pawn)
            {
                pawn.StopMining();
            }
        }
        _move.MoveToPoint(point);

    }
    public override void MoveToPointOneByOneIFYouCantAttack(Vector2 point)
    {
        VoiceSound(40);
        base.MoveToPointOneByOneIFYouCantAttack(point);
    }
    internal override void MineSameResourses(IMiningPoint miningPoint)
    {
        VoiceSound(11);
        base.MineSameResourses(miningPoint);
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

        List<AudioClip> CurentVoises = MainAudio.VoicePawn;
        if (CurentVoises.Count > 0 && Random.Range(1, chance) < 10)
        {
            int index = Random.Range(0, CurentVoises.Count);
            MyAudio.PlayOneShot(CurentVoises[index]);
        }
    }
}

