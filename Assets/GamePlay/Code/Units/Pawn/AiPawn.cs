
using System.Collections;
using UnityEngine;
using Zenject;
public class AiPawn : AiUnit
{

    private PawnUnit pawn;
    private Coroutine actualCorutine;
    private StatePawn statePawn;

    /* [Inject]
     private void Construct(GameLiveRuner gameLive)
     {
         gameLive.RegisterYourself(this);
     }*/
    protected override void startV()
    {
        base.startV();
        pawn = transform.GetComponent<PawnUnit>();
        if (pawn.State is StatePawn _statePawn)
        {
            statePawn = _statePawn;
        }
    } 
    public void StopMining()
    {
        StopAllCoroutines();
        dropItemDown();
        statePawn.ImMining = false;

    }
    public void MineSomthind(IMiningPoint miningPoint)
    {
        if (actualCorutine != null)
        {
            StopCoroutine(actualCorutine);
            actualCorutine = null;
            statePawn.ImMining = false;
        }
        actualCorutine = StartCoroutine(mining(miningPoint.TimeMinMaxMining, miningPoint.ResourceType, miningPoint.CenterPosition));
    }
    private void dropItemDown()
    {
        statePawn.ImHaveFullHands = false;
    }
    IEnumerator mining(Vector2 timeminMan, TypeResource type, Vector3 posMiningPoint)
    {

        while (true)
        {
            //mine

            if (pawn.ICanMine && !statePawn.ImHaveFullHands && Vector2.Distance((Vector2)transform.position, posMiningPoint) < 3)
            {
                pawn.typeResourse = type;
                statePawn.ImMining = true;
                yield return new WaitForSeconds(Random.Range(timeminMan.x, timeminMan.y));
                if (pawn.ICanMine)
                {
                    pawn.typeResourse = type;
                    statePawn.ImHaveFullHands = true;
                }
                statePawn.ImMining = false;
            }
            //movetoHome 
            if (statePawn.ImHaveFullHands && !pawn.ImHome)
            {
                move.MoveToPoint(pawn.game.home.transform.position);
                while (!pawn.ImHome)
                {
                    yield return null;
                }
                move.StopMove();
            }

            //movetoMinePoint 
            if (!statePawn.ImHaveFullHands && !pawn.ICanMine ||
                !statePawn.ImHaveFullHands && pawn.ICanMine && Vector2.Distance((Vector2)transform.position, posMiningPoint) > 3)
            {
                move.MoveToPoint(posMiningPoint);
                while (!pawn.ICanMine || Vector2.Distance((Vector2)transform.position, posMiningPoint) > 3)
                {
                    yield return null;
                }
                move.StopMove();
            }

            //drop
            if (statePawn.ImHaveFullHands && pawn.ImHome)
            {
                dropItemDown();
                pawn.AddResours();

                yield return null;
            }
            yield return null;

        }
    }

}



