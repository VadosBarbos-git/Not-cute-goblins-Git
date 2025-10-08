using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class SquadMove : MonoBehaviour
{
    private SquadAi _ai;

    /* [Inject]
     private void Construct(GameLiveRuner gameLive)
     {
         gameLive.RegisterYourself(this);

     }*/
    public void Start()
    {
        _ai = transform.GetComponent<SquadAi>();
    }
    public virtual void MoveToPoint(Vector2 point)
    {
        List<Vector2> positions = generatePoints(point, _ai.UnityCount);
        for (int i = 0; i < _ai.UnityCount; i++)
        {
            _ai._AiUnits[i].unitMain.MoveComponent.MoveToPoint(positions[i]);
        }
    }
    public virtual void MoveIfYouDontAttack(Vector2 point)
    {
        List<Vector2> positions = generatePoints(point, _ai.UnityCount);
        for (int i = 0; i < _ai.UnityCount; i++)
        {
            if (!_ai._AiUnits[i].unitMain.CanIAttack)
                _ai._AiUnits[i].unitMain.MoveComponent.MoveToPointForAttack(positions[i]);
        }
    }
    private List<Vector2> generatePoints(Vector2 center, int count, float radius = 0.4f, float minDistance = 0.9f)
    {
        radius = radius * count;
        List<Vector2> points = new List<Vector2>();
        int attempts = 100; // Количество попыток найти подходящую точку

        for (int i = 0; i < count; i++)
        {
            bool validPointFound = false;
            while (!validPointFound && attempts > 0)
            {
                attempts--;
                Vector2 newPoint = center + Random.insideUnitCircle.normalized * Random.Range(0.5f, radius);

                // Проверяем дистанцию до всех уже созданных точек
                bool isFarEnough = true;
                foreach (var point in points)
                {
                    if (Vector2.Distance(newPoint, point) < minDistance)
                    {
                        isFarEnough = false;
                        break;
                    }
                }

                if (isFarEnough)
                {
                    points.Add(newPoint);
                    validPointFound = true;
                }
            }
        }

        return points;
    }
}
