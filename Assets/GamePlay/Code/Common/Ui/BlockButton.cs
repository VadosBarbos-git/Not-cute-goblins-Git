
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class BlockButton : MonoBehaviour
{
    public int CoastWood = 4;
    public int CoastGold = 4;
    private GameMain _game;

    [Inject]
    private void Construct(GameMain game)
    {
        _game = game;
    }
    public void TellGameMainAboutCoast()
    {
        _game.CurentCostGold = CoastGold;
        _game.CurentCostWood = CoastWood;
    }
   


}
