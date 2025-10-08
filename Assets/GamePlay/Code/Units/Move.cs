
using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.AI;

public class Move : MonoBehaviour
{
    /*  [Inject]
      private void Construct(GameLiveRuner gameLive)
      {
          gameLive.RegisterYourself(this);
      }*/
    [HideInInspector] public NavMeshAgent agent;
    private AiUnit ai;
    private bool forAttack = false;
    private AudioSource _audio;
    public void Start()
    {
        agent = transform.GetComponent<NavMeshAgent>();
        agent.updateUpAxis = false;
        agent.updateRotation = false;
        ai = GetComponent<AiUnit>();
        _audio = GetComponent<AudioSource>();
    }
    public void MoveToPoint(Vector2 point)
    {
        StopMove();
        Vector3 vec = new Vector3(point.x, point.y, 0);
        agent.SetDestination(vec);
    }
    public void MoveToPointForAttack(Vector2 point)
    {
        StopMove();
        Vector3 vec = new Vector3(point.x, point.y, 0);
        agent.SetDestination(vec);
        forAttack = true;
    }
    public void StopMove()
    {
        if (agent != null)
            agent.ResetPath();
    }
    IEnumerator stopMove(float wait)
    {
        yield return new WaitForSeconds(wait);
        StopMove();
    }

    public void Update()
    {
        if (forAttack)
        {
            if (ai.unitMain.CanIAttack)
            {
                forAttack = false;
                StartCoroutine(stopMove(0.3f));
            }
        }
    }

}
