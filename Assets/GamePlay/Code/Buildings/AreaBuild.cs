using UnityEngine;
using Zenject;

public class AreaBuild : MonoBehaviour, IUpdateSystem
{
    public LayerMask BouidlayerMask;
    public static bool CanIBuild;
    private bool colorVisebl = false;
    private SpriteRenderer sprite;

    [Inject]
    public void Construct(GameLiveRuner gameLive)
    {
        gameLive.RegisterYourself(this);
        sprite = GetComponentInChildren<SpriteRenderer>();
    }
    public void UpdateVoid()
    {
        Vector2 mousPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        RaycastHit2D hit = Physics2D.Raycast(mousPos, Vector2.zero, 0f, BouidlayerMask);
        if (hit.collider != null && hit.collider.gameObject == gameObject)
        {
            if (!CanIBuild)
                CanIBuild = true;
        }
        else
        {
            if (CanIBuild)
                CanIBuild = false;
        }
        changeCollorA();
    }

    private void changeCollorA()
    {




        if (SketchTower.Instance != null && SketchTower.Instance.BuildBlockMouse)
        {
            if (!colorVisebl)
            {
                colorVisebl = true;
                Color color = sprite.color;
                color.a = 250;
                sprite.color = color;
            }
        }
        else
        {
            if (colorVisebl)
            {
                colorVisebl = false;
                Color color = sprite.color;
                color.a = 0;
                sprite.color = color;
            }
        }

    }
}
