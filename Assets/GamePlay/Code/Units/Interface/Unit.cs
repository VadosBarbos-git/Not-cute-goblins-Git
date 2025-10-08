
using System.Collections;
using System.Collections.Generic;
using Assets.GamePlay.Code.Units;
using UnityEngine;
using Zenject;

public class Unit : MonoBehaviour, ISelectable
{
    [SerializeField]
    public GameMain game;
    public HealthBar _HealthBar;
    protected AiUnit _ai;
    protected Move _move;
    protected SquadAi _squadeAi;
    protected float DistanceAttack;

    public virtual HealthUnit Health { get; protected set; }
    public virtual AiUnit Ai { get; protected set; }
    public virtual Move MoveComponent { get; protected set; }
    public virtual AnimatorUnit Animator { get; protected set; }
    public virtual StateUnit State { get; protected set; }
    public virtual FightUnit Fight { get; protected set; }
    public virtual SquadAi SquadAiComponent { get; private set; }
    public bool CanIAttack { get; protected set; }
    protected bool DestroyObj = false;

    /*  [Inject]
      private void Construct(GameLiveRuner gameLive, GameMain game)
      {
          gameLive.RegisterYourself(this);
          this.game = game;
          CanIAttack = false;
      }*/
    protected List<Unit> Opponents = new();
    protected List<BuildAndHealth> OpponentsTowers = new();
    protected Coroutine attack = null;
    protected Unit CurentOpponent = null;
    protected BuildAndHealth CurentTower = null;
    public AudioSource Audio;

    public virtual void Start()
    {
        CanIAttack = false;
        game = GameMain.Instance;
        _squadeAi = GetComponentInParent<SquadAi>();
        DistanceAttack = GetComponent<CapsuleCollider2D>().size.x / 2f;
        _ai = GetComponent<AiUnit>();
        _move = GetComponent<Move>();
        Health.TakeDamageAction += takeDamage;
        Audio = GetComponent<AudioSource>();
    }
    public virtual void Update()
    {
        float distTower = 10000;
        float distUnit = 10000;
        Unit curOponent = null;
        BuildAndHealth curTower = null;
        if (!DestroyObj && attack == null)
        {
            if (Opponents.Count > 0)
            {
                curOponent = closeOponent(Opponents);
                if (curOponent != null)
                    distUnit = Vector2.Distance(curOponent.transform.position, transform.position);
            }

            if (OpponentsTowers.Count > 0)
            {
                curTower = closeOponent(OpponentsTowers);
                if (curTower != null)
                    distTower = Vector2.Distance(curTower.transform.position, transform.position);
            }

            if (distUnit > distTower)
            {
                if (curTower != null)
                {
                    attack = StartCoroutine(Attack(curTower));
                }
            }
            else
            {
                if (curOponent != null)
                {
                    attack = StartCoroutine(Attack(curOponent));
                }
            }
            lookForOpponents();
            lookForTowers();

            CanIAttack = (OpponentsTowers.Count + Opponents.Count) > 0 ? true : false;

        }
    }
    public virtual void HitOpponent()
    {
        if (CurentOpponent != null)
        {
            CurentOpponent.Health.TakeDamage(Fight.Damage);
        }
        if (CurentTower != null)
        {
            CurentTower.HP.TakeDamage(Fight.Damage);
        }
        ClearAttack();
    }
    public void ClearAttack()
    {
        CurentOpponent = null;
        CurentTower = null;
        attack = null;
    }

    protected Unit closeOponent(List<Unit> units)
    {
        for (int i = Opponents.Count - 1; i >= 0; i--)
        {
            if (Opponents[i] == null)
            {
                Opponents.RemoveAt(i);
            }
        }
        if (Opponents.Count < 1)
        {
            return null;
        }
        float distance = Vector2.Distance(transform.position, Opponents[0].Ai.transform.position);
        int index = 0;
        for (int i = 0; i < Opponents.Count; i++)
        {
            float distance2 = Vector2.Distance(transform.position, Opponents[i].Ai.transform.position);
            if (distance2 < distance)
            {
                distance = distance2;
                index = i;
            }
        }
        return Opponents[index];
    }
    protected BuildAndHealth closeOponent(List<BuildAndHealth> towers)
    {
        for (int i = OpponentsTowers.Count - 1; i >= 0; i--)
        {
            if (OpponentsTowers[i] == null)
            {
                OpponentsTowers.RemoveAt(i);
            }
        }
        if (OpponentsTowers.Count < 1)
        {
            return null;
        }
        float distance = Vector2.Distance(transform.position, OpponentsTowers[0].transform.position);
        int index = 0;
        for (int i = 0; i < OpponentsTowers.Count; i++)
        {
            float distance2 = Vector2.Distance(transform.position, OpponentsTowers[i].transform.position);
            if (distance2 < distance)
            {
                distance = distance2;
                index = i;
            }
        }
        return OpponentsTowers[index];
    }
    protected IEnumerator Attack(Unit curOponent)
    {
        if (curOponent.Health.ImLive)
        {
            CurentOpponent = curOponent;
            yield return Animator.SetTrigerAttack(curOponent.transform.position);
            yield return null;
        }
    }
    protected IEnumerator Attack(BuildAndHealth curTower)
    {
        CurentTower = curTower;
        yield return Animator.SetTrigerAttack(curTower.transform.position);
        yield return null;
    }
    protected void takeDamage(int value)
    {
        if (!Health.ImLive)
        {
            Animator.Hit(value);
            changeHealthBar();
            deathUnit();
        }
        else
        {
            Animator.Hit(value);
            changeHealthBar();
        }
    }
    protected void changeHealthBar()
    {
        if (Health.CurentHealth != Health.MaxHealth)
        {
            float value = (float)Health.CurentHealth / (float)Health.MaxHealth;
            _HealthBar.ChangeHealthBar(value);
            if (value > 0.01)
            {
                _HealthBar.gameObject.SetActive(true);
            }
            else
            {
                _HealthBar.gameObject.SetActive(false);
            }
        }
    }
    protected void deathUnit()
    {
        GetComponentInParent<SquadAi>().DelateSameUnitFromMainGameAmdSquade(this);
        MoveComponent.StopMove();
        Animator.Death();
    }
    public void DestroyGameObjectWithautAnimation()
    {
        GetComponentInParent<SquadAi>().DelateSameUnitFromMainGameAmdSquade(this);
        MoveComponent.StopMove();
        DestroyGameObject();
    }
    public void DestroyGameObject()
    {
        DestroyObj = true;
        StartCoroutine(destroy());
    }
    IEnumerator destroy()
    {
        yield return null;
        yield return null;
        Destroy(gameObject);
    }

    private void lookForOpponents()
    {
        Opponents.Clear();
        for (int i = 0; i < game.AllUnits.Count; i++)
        {
            Unit unit = game.AllUnits[i];
            if (unit == null || unit.transform == null) continue;

            if (unit.State.ImEnemy != State.ImEnemy)
            {
                if (unit == null) continue;
                if (Vector2.Distance(unit.transform.position, transform.position) < DistanceAttack)
                {
                    if (!Opponents.Contains(unit))
                        Opponents.Add(unit);
                }
            }
        }

    }
    private void lookForTowers()
    {
        if (!State.ImEnemy)
            return;

        OpponentsTowers.Clear();
        for (int i = 0; i < game.AllTowers.Count; i++)
        {
            BuildAndHealth tower = game.AllTowers[i];
            if (tower == null || tower.transform == null) continue;
            if (Vector2.Distance(tower.transform.position, transform.position) < DistanceAttack)
            {
                if (!OpponentsTowers.Contains(tower))
                    OpponentsTowers.Add(tower);
            }

        }

    }



}
