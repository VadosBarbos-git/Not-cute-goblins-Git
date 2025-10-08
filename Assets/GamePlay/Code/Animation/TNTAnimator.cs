
using System.Collections.Generic;
using UnityEngine;
using Zenject;

class TNTAnimator : AnimatorUnit
{
    protected TNTGoblinUnit goblinTNT;

    public override void Start()
    {
        base.Start();
        goblinTNT = transform.parent.GetComponent<TNTGoblinUnit>();
    }
    public override void Update()
    {
        base.Update();
    }
    public void CriateTNTStick()
    {
        if (UnitMain is TNTGoblinUnit goblin)
        {
            goblin.CriateTntStick();
        }
    }
    public override void Hit(int damage)
    {
        base.Hit(damage);
        if (!MainAudioController.PlayEfects) return;
        if (Random.Range(1, 101) > 25)
        {
            List<AudioClip> HitGoblins = AudioControler.HitGoblins;
            int index = Random.Range(0, HitGoblins.Count);
            UnitMain.Audio.PlayOneShot(HitGoblins[index]);
        }
    }
    public override void AttackSound()
    {
        base.AttackSound();
        if (!MainAudioController.PlayEfects) return;
        if (Random.Range(1, 101) > 20)
        {
            List<AudioClip> AttackTnt = AudioControler.AttackTNT;
            int index = Random.Range(0, AttackTnt.Count);
            UnitMain.Audio.PlayOneShot(AttackTnt[index]);
        }
    }
}


