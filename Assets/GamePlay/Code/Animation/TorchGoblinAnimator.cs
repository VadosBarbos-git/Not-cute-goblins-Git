
using System.Collections.Generic;
using UnityEngine;
using Zenject;

class TorchGoblinAnimator : AnimatorUnit
{
    
    protected TorchGoblinUnit goblin;

    public override void Start()
    {
        base.Start();
        goblin = transform.parent.GetComponent<TorchGoblinUnit>();
    }
    public override void Update()
    {
        base.Update();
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
        if (Random.Range(1, 101) > 30)
        {
            List<AudioClip> AttackTorch = AudioControler.AttackTorch;
            int index = Random.Range(0, AttackTorch.Count);
            UnitMain.Audio.PlayOneShot(AttackTorch[index]);
        }
    }

}
