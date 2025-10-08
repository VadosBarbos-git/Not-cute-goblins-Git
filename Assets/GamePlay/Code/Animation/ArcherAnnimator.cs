

using System.Collections.Generic;
using UnityEngine;

public class ArcherAnnimator : AnimatorUnit
{

    protected ArcherUnit archer;

    public override void Start()
    {
        base.Start();
        archer = transform.parent.GetComponent<ArcherUnit>();
    }
    public override void Update()
    {
        base.Update();
    }
    public void CriateArow()
    {
        if (UnitMain is ArcherUnit archer)
        {
            archer.CriateArow();
        }
    }
    public override void Hit(int damage)
    {
        base.Hit(damage);
        if (!MainAudioController.PlayEfects) return;
        if (Random.Range(1, 101) > 25)
        {
            List<AudioClip> HitPeople = AudioControler.HitPeople;
            int index = Random.Range(0, HitPeople.Count);
            UnitMain.Audio.PlayOneShot(HitPeople[index]);
        }
    }
    public override void AttackSound()
    {
        base.AttackSound();
        if (!MainAudioController.PlayEfects) return;
        if (Random.Range(1, 101) > 30)
        {
            List<AudioClip> AttackArrow = AudioControler.AttackArrow;
            int index = Random.Range(0, AttackArrow.Count);
            UnitMain.Audio.PlayOneShot(AttackArrow[index]);
        }
    }
}


