
using System.Collections;
using System.Collections.Generic;
using Assets.GamePlay.Code.Units;
using UnityEngine;

public class PawnUnit : Unit, IMiner
{
    private PawnAminator _animator;
    private StatePawn _stateComponent = new(false);
    private HealthUnit health = new(100);
    private FightUnit _fight = new(9);
    public int HP => health.CurentHealth;
    public bool ImHome { get; private set; }

    public override HealthUnit Health => health;
    public override AiUnit Ai => _ai;
    public override Move MoveComponent => _move;
    public override AnimatorUnit Animator => _animator;
    public override StateUnit State => _stateComponent;
    public override FightUnit Fight => _fight;
    public override SquadAi SquadAiComponent => _squadeAi;



    public TypeResource typeResourse = TypeResource.Wood;
    public int ManyGold = 1;
    public int ManyWood = 1;
    public bool ICanMine { get; private set; }
    public bool IAmBuilding { get; private set; }


    public override void Start()
    {
        base.Start();
        _animator = GetComponentInChildren<PawnAminator>();
    }
    internal void AddResours()
    {
        _stateComponent.ImHaveFullHands = false;
        if (typeResourse == TypeResource.Gold)
        {
            game.AddGold(ManyGold);
        }
        else
        {
            game.AddWood(ManyWood);
        }
    }


    //Colision With Home or MinePoint
    private void OnTriggerEnter2D(UnityEngine.Collider2D collider)
    {
        if (collider.GetComponent<IMiningPoint>() && !ICanMine)
        {
            ICanMine = true;
            Debug.Log("triger ICanMine");
        }
        if (collider.GetComponent<Home>() && !ImHome)
            ImHome = true;

        tryToBuildSomthing(collider);
    }
    private void OnTriggerExit2D(UnityEngine.Collider2D collider)
    {
        if (collider.GetComponent<IMiningPoint>() && ICanMine)
        {
            Debug.Log("triger ICanMine = false");
            ICanMine = false;
        }
        if (collider.GetComponent<Home>() && ImHome)
            ImHome = false;

    }
    private void tryToBuildSomthing(Collider2D collider)
    {
        BuildSomthing build = collider.GetComponent<BuildSomthing>();
        if (build != null)
        {
            StartCoroutine(building());
        }
    }
    IEnumerator building()
    {
        List<Collider2D> Samecollision = trigerSameColider("BuildMask");
        while (Samecollision.Count > 0)
        {
            IAmBuilding = true;
            _animator.Build(IAmBuilding);
            yield return new WaitForSeconds(0.3f);
            Samecollision = trigerSameColider("BuildMask");
        }
        IAmBuilding = false;
        _animator.Build(IAmBuilding);
    }
    public void TryBuild()
    {
        List<Collider2D> results = trigerSameColider("BuildMask");
        for (int i = 0; i < results.Count; i++)
        {
            results[i].GetComponent<BuildSomthing>().AddPoint();
        }
    }
    private List<Collider2D> trigerSameColider(string layerMask)
    {
        Collider2D myCollider = GetComponent<Collider2D>();
        List<Collider2D> results = new();

        ContactFilter2D filter = new ContactFilter2D();
        filter.useLayerMask = true;
        filter.layerMask = LayerMask.GetMask(layerMask);
        filter.useTriggers = true;
        myCollider.Overlap(filter, results);
        return results;
    }

}
