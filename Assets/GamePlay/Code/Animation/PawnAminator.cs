
using System.Collections.Generic;
using UnityEngine;

public class PawnAminator : AnimatorUnit
{

    protected PawnUnit pawn;
    protected StatePawn stetePawn;

    public override void Start()
    {
        base.Start();

        pawn = transform.parent.GetComponent<PawnUnit>();
        if (pawn.State is StatePawn _stetePawn)
        {
            this.stetePawn = _stetePawn;
        }
        stetePawn.IChangeMining += mine;
        stetePawn.IChangeFullHands += hands;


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
            List<AudioClip> HitPeople = AudioControler.HitPeople;
            int index = Random.Range(0, HitPeople.Count);
            UnitMain.Audio.PlayOneShot(HitPeople[index]);
        }
    }
    private void hands()
    {
        if (stetePawn.ImHaveFullHands)
        {
            spriteItem.enabled = true;
            spriteItem.sprite = pawn.typeResourse == TypeResource.Gold ? PublicResources.Gold : PublicResources.Wood;
        }
        else
        {
            spriteItem.enabled = false;
        }
        ImCarying(stetePawn.ImHaveFullHands);
    }//Action
    private void mine()
    {
        if (pawn.typeResourse == TypeResource.Gold)
        {
            isImAttacking(false);
            isImMaking(stetePawn._ImMining);
        }
        else
        {
            isImMaking(false);
            isImAttacking(stetePawn._ImMining);
        }
    }//Action

    public void isImMaking(bool value) => _animator.SetBool("Make", value);
    public void ImCarying(bool value) => _animator.SetBool("ICaryItem", value);
    public void Build(bool value)
    {
        if (_animator.GetBool("Build") != value)
            _animator.SetBool("Build", value);
    }
    public void AddSamePointsToBuilding()
    {
        pawn.TryBuild();
    }
    public override void AttackSound()
    {
        base.AttackSound();
        if (!MainAudioController.PlayEfects) return;
        if (Random.Range(1, 101) > 50)
        {
            List<AudioClip> AttackSword = AudioControler.AttackSword;
            int index = Random.Range(0, AttackSword.Count);
            UnitMain.Audio.PlayOneShot(AttackSword[index]);
        }
    }

}
