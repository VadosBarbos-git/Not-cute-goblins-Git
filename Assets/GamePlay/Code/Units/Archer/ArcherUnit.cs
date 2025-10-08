
using Assets.GamePlay.Code.Units;
using UnityEngine;

public class ArcherUnit : Unit
{
    private ArcherAnnimator _animator;
    private StateArcher _stateComponent = new(false);
    private HealthUnit health = new(100);
    private FightUnit _fight = new(40);
    public int HP => health.CurentHealth;

    public override HealthUnit Health => health;
    public override AiUnit Ai => _ai;
    public override Move MoveComponent => _move;
    public override AnimatorUnit Animator => _animator;
    public override StateUnit State => _stateComponent;
    public override FightUnit Fight => _fight;
    public override SquadAi SquadAiComponent => _squadeAi;

    public override void Start()
    {
        base.Start();
        _animator = GetComponentInChildren<ArcherAnnimator>();
    }
    //Colision With Home or MinePoint 

    public void CriateArow()
    {
        if (CurentOpponent != null)
        {
            GameObject arow = Instantiate(PublicResources.Arow, transform.position, Quaternion.identity);
            Arow script = arow.GetComponent<Arow>();
            script.Launch(transform.position, CurentOpponent.transform.position, this);
        }
        else
        {
            ClearAttack();
        }
    }


}

