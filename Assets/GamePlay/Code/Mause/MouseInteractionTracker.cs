
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using Zenject;

public class MouseInteractionTracker : IUpdateSystem
{
    private Vector3 startMousePosition;
    private Vector3 endMousePosition;

    private float _lastClickTimeL;
    private const float _doubleClickThreshold = 0.3f;
    private const float _timeFromDownAndUp = 0.2f;

    public List<Collider2D> HighlightObjects = new();
    private bool MouseOnUi = false;



    private MouseInteractionVisualizer _vizual;
    private GameMain _game;
    private MouseComands _mauseComands;

    [Inject]
    private void Construct(MouseInteractionVisualizer vizual, GameMain game)
    {
        _vizual = vizual;
        _game = game;
        _mauseComands = new(game);

    }
    public void UpdateVoid()
    {
        if (SketchTower.Instance == null || !SketchTower.Instance.BuildBlockMouse)
        {
            highlight();
            if (_game.isSelectedSameUnit)
            {
                makeSameComandsRightClock();
            }
        }
        else
        {
            if (Input.GetMouseButtonDown(0) && !MousOnUi())
            {
                if (SketchTower.Instance != null)
                    SketchTower.Instance.TryToBuildTowerOrClose(true);
            }

            if (Input.GetMouseButtonDown(1) && !MousOnUi())
            {
                if (SketchTower.Instance != null)
                    SketchTower.Instance.TryToBuildTowerOrClose(false);
            }
        }

    }
    private bool MousOnUi() => EventSystem.current.IsPointerOverGameObject();



    private void highlight()
    {
        if (Input.GetMouseButtonDown(0) && !MousOnUi())
        {
            float timeSinceLastClick = Time.time - _lastClickTimeL;
            _lastClickTimeL = Time.time;
            if (timeSinceLastClick <= _doubleClickThreshold)
            {
                dobleLeftClick();
            }
            else
            {
                startMousePosition = Input.mousePosition;
                _vizual.SetLineTrue();
                _game.UnselectColliders();
            }

        }
        if (Input.GetMouseButton(0) && !MousOnUi())
        {
            endMousePosition = Input.mousePosition;
            _vizual.LineUpdate(startMousePosition, endMousePosition);

        }
        if (Input.GetMouseButtonUp(0) && !MousOnUi())
        {
            if (Time.time - _lastClickTimeL > _timeFromDownAndUp || Vector2.Distance(startMousePosition, endMousePosition) > 0.1f)
            {
                _game.SelectCollisionWithautColliders(startMousePosition, endMousePosition);
                _vizual.SetLineFalse();
            }
        }
        if (Input.GetMouseButtonUp(0) && MousOnUi())
        {
            _vizual.SetLineFalse();
        }
    }

    private void makeSameComandsRightClock()
    {
        if (Input.GetMouseButtonDown(1) && !MousOnUi())
        {
            Vector3 pointMouse = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Collider2D sameCollider = findSameColliders(pointMouse);
            if (sameCollider == null)
            {
                _mauseComands.MakeSameComands(pointMouse);
            }
            else
            {
                _mauseComands.MakeSameComands(sameCollider);
            }
            // _game.MoveSelectSquade(Camera.main.ScreenToWorldPoint(Input.mousePosition)); 
        }

    }
    private Collider2D findSameColliders(Vector3 start)
    {
        Collider2D result = new();
        Vector2 worldMin = start;
        int layerMask = LayerMask.GetMask("ComandUnits");
        RaycastHit2D hit = Physics2D.Raycast(worldMin, Vector2.zero, 1000, layerMask);
        if (hit.collider != null)
        {
            result = hit.collider;
        }
        return result;
    }

    private void dobleLeftClick()
    {
        startMousePosition = Input.mousePosition;
        _game.SelectCollidersInPoint(startMousePosition);
    }

}
