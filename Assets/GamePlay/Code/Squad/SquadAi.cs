
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class SquadAi : MonoBehaviour
{
    public List<AiUnit> _AiUnits = new();
    public bool IsSquadeSeklecting { get; private set; }
    public int UnityCount => _AiUnits.Count;
    protected SquadMove _move;
    protected GameMain gameMain;
    protected Coroutine CurentCorutine;
    public bool LiveSquade = true;
    protected MainAudioController MainAudio;
    protected AudioSource MyAudio;

    /* [Inject]
     private void Construct(GameLiveRuner gameLive, GameMain game)
     {
         gameMain = game;
         gameLive.RegisterYourself(this);
     }*/
    public void Start()
    {
        gameMain = GameMain.Instance;
        _move = transform.GetComponent<SquadMove>();
        int count = transform.childCount;
        for (int i = 0; i < count; i++)
        {
            _AiUnits.Add(transform.GetChild(i).GetComponent<AiUnit>());
        }
        for (int i = 0; i < count; i++)
        {
            gameMain.AddSameUnits(transform.GetChild(i).GetComponent<Unit>());
        }
        MyAudio = GetComponent<AudioSource>();
        MainAudio = GameObject.FindGameObjectWithTag("MainAudioController").GetComponent<MainAudioController>();
    }
    public void DelateSameUnitFromMainGameAmdSquade(Unit unit)
    {
        if (_AiUnits.Contains(unit.Ai))
            _AiUnits.Remove(unit.Ai);
        gameMain.DelateSameUnits(unit, this);
    }
    public void DestroyALlSqude()
    {
        while (_AiUnits.Count > 0)
        {

            for (int i = 0; i < _AiUnits.Count; i++)
            {
                _AiUnits[i].unitMain.DestroyGameObjectWithautAnimation();
            }
            LiveSquade = false;
        }
        //StartCoroutine(destroySquade());
    }
    IEnumerator destroySquade()
    {
        LiveSquade = false;
        yield return null;
        yield return null;
        yield return null;
        Destroy(gameObject);

    }


    public virtual void MoveToPoint(Vector2 point)
    {
        _move.MoveToPoint(point);
    }
    public virtual void MoveToPointOneByOneIFYouCantAttack(Vector2 point)
    {
        _move.MoveIfYouDontAttack(point);
    }
    public void SelectSquade()
    {
        IsSquadeSeklecting = true;
        foreach (var unit in _AiUnits)
        {
            unit.transform.GetChild(0).GetComponent<OutliningObject>().SelectObject();
        }
    }
    public void UnselectSquade()
    {
        IsSquadeSeklecting = false;
        foreach (var unit in _AiUnits)
        {
            unit.transform.GetChild(0).GetComponent<OutliningObject>().UnselectObject();
        }
    }
    internal virtual void MineSameResourses(IMiningPoint miningPoint)
    {
        foreach (var item in _AiUnits)
        {
            if (item is AiPawn pawn)
                pawn.MineSomthind(miningPoint);
        }
    }
    public void AttackOponents(List<Unit> units)
    {
        List<Unit> Units = new(units);

        if (CurentCorutine == null)
            CurentCorutine = StartCoroutine(SquadeAttack(Units));
    }
    public void AttackOponents(List<BuildAndHealth> towers)
    {
        List<BuildAndHealth> Towers = new(towers);

        if (CurentCorutine == null)
            CurentCorutine = StartCoroutine(SquadeAttack(Towers));
    }
    IEnumerator SquadeAttack(List<Unit> units)
    {
        yield return new WaitForSeconds(1);

        Unit unit = closestOpponent(units);
        if (unit != null)
        {
            Vector2 LastPosUnit = unit.Ai.transform.position;
            MoveToPointOneByOneIFYouCantAttack(LastPosUnit);
            yield return null;
        }
        CurentCorutine = null;
        yield return null;
    }
    IEnumerator SquadeAttack(List<BuildAndHealth> towers)
    {
        yield return new WaitForSeconds(1);

        BuildAndHealth tower = closestOpponent(towers);
        if (tower != null)
        {
            Vector2 LastPosUnit = tower.transform.position;
            MoveToPointOneByOneIFYouCantAttack(LastPosUnit);
        }
        yield return null;
        CurentCorutine = null;
    }

    private Unit closestOpponent(List<Unit> units)
    {
        if (!LiveSquade) return null;
        if (units.Count < 1 || units == null)
        {
            return null;
        }
        if (units[0] == null || units[0].Ai == null) return null;
        float distance = Vector2.Distance(units[0].Ai.transform.position, transform.position);
        int index = 0;
        for (int i = 0; i < units.Count; i++)
        {

            if (units[i] != null && units[i].Ai != null)
            {
                Vector3 posOponent = units[i].Ai.transform.position;
                if (Vector2.Distance(posOponent, transform.position) < distance)
                {
                    distance = Vector2.Distance(posOponent, transform.position);
                    index = i;
                }
            }
        }
        return units[index];

    }
    private BuildAndHealth closestOpponent(List<BuildAndHealth> towers)
    {

        float distance = 10000;
        int index = 0;
        for (int i = 0; i < towers.Count; i++)
        {
            if (towers[i] == null) continue;
            Vector3 posOponent = towers[i].transform.position;
            if (Vector2.Distance(posOponent, transform.position) < distance)
            {
                distance = Vector2.Distance(posOponent, transform.position);
                index = i;
            }
        }
        return towers[index];
    }
}
