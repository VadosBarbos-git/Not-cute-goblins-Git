using UnityEngine;
using Zenject;

public class OpenDownPanel : MonoBehaviour
{
    private GameMain _game;
    private HideSquadeButton hideSquade;
    public GameObject PawnPanel;
    public GameObject WarriorPanel;
    public GameObject ArcherPanel;
    [Inject]
    private void Construct(GameMain game)
    {
        _game = game;
        hideSquade = GetComponent<HideSquadeButton>();
    }
    public void OpenPanel()
    {
        if (hideSquade.unitSqad is PawnUnit pawn)
        {
            PawnPanel.SetActive(true);
        }
        else if (hideSquade.unitSqad is WarriorUnit warior)
        {
            WarriorPanel.SetActive(true);
        }
        else if (hideSquade.unitSqad is ArcherUnit archer)
        {
            ArcherPanel.SetActive(true);
        }
        else
        {
            Debug.Log("Тебе стоит убрать  возможность выделять эту группу ");
        }

    }


}
