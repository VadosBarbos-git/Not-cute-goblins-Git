using UnityEngine;
using Zenject;

public class AITorchGoblin : AiUnit
{
    private GameMain main;
  /*  [Inject]
    private void Construct(GameLiveRuner game, GameMain main)
    {
        this.main = main;
        game.RegisterYourself(this);
    }*/
    protected override void startV()
    {
        main = GameMain.Instance;
        base.startV();
    }




}
