
using System.Collections.Generic;
using UnityEngine;
using Zenject;

class WarriorAnimator : AnimatorUnit
{

    protected WarriorUnit warrior;
    public override void AttackSound()
    {
        base.AttackSound();
        if (!MainAudioController.PlayEfects) return;
        if (Random.Range(1, 101) > 20)
        {
            List<AudioClip> AttackSword = AudioControler.AttackSword;
            int index = Random.Range(0, AttackSword.Count);
            UnitMain.Audio.PlayOneShot(AttackSword[index]);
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

    public override void Start()
    {
        base.Start();
        warrior = transform.parent.GetComponent<WarriorUnit>();
    }
    public override void Update()
    {
        base.Update();
    }
}

