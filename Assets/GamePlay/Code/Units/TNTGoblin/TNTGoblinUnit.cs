
using Assets.GamePlay.Code.Units; 
using UnityEngine;

class TNTGoblinUnit : Unit
{
    private TNTAnimator _animator;
    private TNTGoblinState _stateComponent = new(true);
    private HealthUnit health = new(100);
    private FightUnit _fight = new(15);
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
        _animator = GetComponentInChildren<TNTAnimator>();
    }

    public void CriateTntStick()
    {
        if (CurentOpponent != null)
        {
            GameObject stick = Instantiate(PublicResources.TntStick, transform.position, Quaternion.identity);
            TntStick script = stick.GetComponent<TntStick>();
            script.Launch(transform.position, CurentOpponent.transform.position, this);
            return;
        }

        if (CurentTower != null)
        {
            GameObject stick = Instantiate(PublicResources.TntStick, transform.position, Quaternion.identity);
            TntStick script = stick.GetComponent<TntStick>();
            script.Launch(transform.position, CurentTower.transform.position, this);
        }
        else
        {
            ClearAttack();
        }
    }

}


