 
using Assets.GamePlay.Code.Units;
using UnityEngine; 

class TorchGoblinUnit : Unit
{

    private TorchGoblinAnimator _animator;
    private TorchState _stateComponent = new(true);
    private HealthUnit health = new(180);
    private FightUnit _fight = new(12);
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
        _animator = GetComponentInChildren<TorchGoblinAnimator>(); 
    }
     
    //Colision With Home or MinePoint
    
    
}

