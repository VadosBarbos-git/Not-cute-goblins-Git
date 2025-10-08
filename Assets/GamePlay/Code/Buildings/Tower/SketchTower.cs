using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class SketchTower : MonoBehaviour
{
    private SpriteRenderer Tower;
    private SpriteRenderer Archer;
    private Borders border;

    public Color Green;
    public Color Red;
    private bool colorGreen;

    public bool BuildBlockMouse = false;
    public static SketchTower Instance;

    private GameMain _game;
    public void ConstructGame(GameMain game)
    {
        _game = game;
    }
    private void OnEnable()
    {
        if (Instance != null)
            SketchTower.Instance.destroyMyself();
        Instance = this; 
        Tower = GetComponent<SpriteRenderer>();
        Archer = GetComponentInChildren<SpriteRenderer>();
        border = GetComponentInChildren<Borders>();
        BuildBlockMouse = true;
        Tower.color = Red;
        Archer.color = Red;
        colorGreen = false;
    }
    private void OnDestroy()
    {
        BuildBlockMouse = false;
        Instance = null;
    }
    public void Update()
    {
        collorTower();
        moveSketch();
    }
    private void collorTower()
    {
        if (AreaBuild.CanIBuild && !border.TrigerWithOtherBorders)
        {
            if (!colorGreen)
            {
                Tower.color = Green;
                Archer.color = Green;
                colorGreen = true;
            }
        }
        else
        {
            if (colorGreen)
            {
                Tower.color = Red;
                Archer.color = Red;
                colorGreen = false;
            }

        }
    }
    private void moveSketch()
    {
        Vector3 pos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        transform.position = new Vector3(pos.x, pos.y, 0);
    }
    public void TryToBuildTowerOrClose(bool leftClick)
    {
        if (leftClick)
        {
            if (AreaBuild.CanIBuild && !border.TrigerWithOtherBorders)
                _game.BuildTowerOnPoint();

        }
        destroyMyself();
    }
    public void destroyMyself()
    {
        Destroy(gameObject);
    }

}
