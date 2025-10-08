
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;


public class SherchObject : MonoBehaviour
{
    // public GameObject UnitObj; 
    private Unit unit;
    private bool ImEnemy;
    private List<Unit> OpponentsSherch = new();
    private List<BuildAndHealth> TowersOponents = new();
    private GameMain gameMain;
    public float DistanceSerchFomMove = 4;
    /*  [Inject]
      private void Construct(GameLiveRuner gameLive, GameMain game, CursoreChange cursor)
      {
          gameLive.RegisterYourself(this);
          gameMain = game;

      }*/
    public void Start()
    {
        gameMain = GameMain.Instance;
        unit = transform.parent.parent.GetComponent<Unit>();
        ImEnemy = unit.State.ImEnemy;


        StartCoroutine(searchCorutine());
    }
    private IEnumerator searchCorutine()
    {
        while (unit.Health.ImLive)
        {
            yield return new WaitForSeconds(1);
            searchOpponents();
            if (ImEnemy)
                searchTower();
            TrySendListToSquade();
        }
    }
    private void TrySendListToSquade()
    {
        float closeUnit = 10000, closeTower = 10000;

        if (OpponentsSherch.Count > 0)
        {
            for (int i = 0; i < OpponentsSherch.Count; i++)
            {
                if (OpponentsSherch[i] != null)
                {
                    float dist = Vector2.Distance(OpponentsSherch[i].transform.position, transform.position);
                    if (dist < closeUnit)
                    {
                        closeUnit = dist;
                    }
                }
            }
        }
        if (TowersOponents.Count > 0)
        {
            for (int i = 0; i < TowersOponents.Count; i++)
            {
                if (TowersOponents[i] != null)
                {
                    float dist = Vector2.Distance(TowersOponents[i].transform.position, transform.position);
                    if (dist < closeTower)
                    {
                        closeTower = dist;
                    }
                }
            }
        }

        if (closeTower < closeUnit)
        {
            if (TowersOponents.Count > 0)
            {
                unit.GetComponentInParent<SquadAi>().AttackOponents(TowersOponents);
                TowersOponents.Clear();
            }
        }
        else
        {
            if (OpponentsSherch.Count > 0)
            {
                unit.GetComponentInParent<SquadAi>().AttackOponents(OpponentsSherch);
                OpponentsSherch.Clear();
            }
        }

    }
    private void searchOpponents()
    {
        for (int i = 0; i < gameMain.AllUnits.Count; i++)
        {
            Unit unit = gameMain.AllUnits[i];
            if (unit == null || unit.State.ImEnemy == ImEnemy) continue;

            if (Vector2.Distance(unit.Ai.transform.position, transform.position) > DistanceSerchFomMove)
            { continue; }

            if (!OpponentsSherch.Contains(unit))
                OpponentsSherch.Add(unit);

        }
    }
    private void searchTower()
    {
        for (int i = 0; i < gameMain.AllTowers.Count; i++)
        {
            BuildAndHealth tower = gameMain.AllTowers[i];
            if (tower == null) continue;

            if (Vector2.Distance(tower.transform.position, transform.position) > DistanceSerchFomMove)
            { continue; }

            if (!TowersOponents.Contains(tower))
                TowersOponents.Add(tower);
        }
    }



}

