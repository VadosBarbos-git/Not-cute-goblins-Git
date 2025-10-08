

using UnityEngine; 

public class AiUnit : MonoBehaviour 
{
    protected Coroutine CurentCorutine;
    protected Move move;
    public Unit unitMain;
    public void Start()
    {
        startV();
    }
    protected virtual void startV()
    {
        move = transform.GetComponent<Move>();
        unitMain = GetComponent<Unit>();
    } 
}
