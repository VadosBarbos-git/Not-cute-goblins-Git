
public class StateUnit
{
    public bool imSelecting = false;
    public bool ImEnemy = false;
    public bool IMoving = false;
    public StateUnit(bool imEnemy)
    {
        this.ImEnemy = imEnemy;
    }
}

