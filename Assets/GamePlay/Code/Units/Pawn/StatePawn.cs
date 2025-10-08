using System;
public class StatePawn : StateUnit
{

 
    private bool _ImHaveFullHands = false;
    public bool _ImMaking = false;
    public bool _ImMining = false;

    public StatePawn(bool imEnemy) : base(imEnemy)
    {
    }

    public event Action IChangeMining;
    public event Action IChangeFullHands;


   
    public bool ImHaveFullHands { get => _ImHaveFullHands; set { _ImHaveFullHands = value; IChangeFullHands?.Invoke(); } }
    public bool ImMaking { get => _ImMaking; set { _ImMaking = value; } }
    public bool ImMining { get => _ImMining; set { _ImMining = value; IChangeMining?.Invoke(); } }
}

