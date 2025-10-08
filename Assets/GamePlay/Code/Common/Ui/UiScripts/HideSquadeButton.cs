
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class HideSquadeButton : MonoBehaviour, IUpdateSystem
{

    private GameMain _game;
    private bool hideSquadeButton;
    public Unit unitSqad;

    [Inject]
    private void Construct(GameLiveRuner gameLive, GameMain game)
    {
        gameLive.RegisterYourself(this);
        _game = game;
    }


    // Update is called once per frame
    public void UpdateVoid()
    {
        if (_game.isSelectedSameUnit && _game.selectObject != null && _game.selectObject is Unit unit && hideSquadeButton)
        {
            transform.GetComponent<Button>().enabled = true;
            transform.GetComponent<Image>().enabled = true;
            for (int i = 0; i < transform.childCount; i++)
            {
                transform.GetChild(i).gameObject.SetActive(true);
            }
            hideSquadeButton = false;
            unitSqad = unit;
        }
        else if (!_game.isSelectedSameUnit && !hideSquadeButton)
        {
            transform.GetComponent<Button>().enabled = false;
            transform.GetComponent<Image>().enabled = false;
            for (int i = 0; i < transform.childCount; i++)
            {
                transform.GetChild(i).gameObject.SetActive(false);
            }
            hideSquadeButton = true;
            unitSqad = null;
        }
    }
}
