
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class CursoreChange : MonoBehaviour, IStartSystem, IUpdateSystem
{
    public Texture2D Sword;
    public Texture2D Mine;
    public Texture2D Defalt;
    private GameMain _game;
    private bool SetDefalt = false;
    private Dictionary<Vector3, float> allMinePoints = new();

    public static bool CursorIsAttack { get; private set; }
    [Inject]
    public void Construct(GameLiveRuner gameLive, GameMain game)
    {
        gameLive.RegisterYourself(this);
        _game = game;
    }
    public void StartVoid()
    {
        DefoultCursore();
        CursorIsAttack = false;
    }
    public void AttackCursore()
    {
        Cursor.SetCursor(Sword, Vector2.zero, CursorMode.Auto);
        CursorIsAttack = true;
    }
    public void DefoultCursore()
    {
        Vector2 vec = new Vector2(20f, 20f);
        Cursor.SetCursor(Defalt, vec, CursorMode.Auto);
        CursorIsAttack = false;
    }
    public void MineCursore()
    {
        Cursor.SetCursor(Mine, Vector2.zero, CursorMode.Auto);
        CursorIsAttack = false;
    }
    public void AddMinePositio(Vector3 position, float radius)
    {

        allMinePoints.Add(position, radius);
    }

    public void UpdateVoid()
    {
        bool IOnEnemy = false;
        bool OnMinePos = false;
        if (_game.isSelectedSameUnit)
        {
            IOnEnemy = CheckAttack(IOnEnemy);
            OnMinePos = ChachMineCursor(OnMinePos);
        }

        if (SetDefalt && !IOnEnemy && !OnMinePos)
        {
            DefoultCursore();
            SetDefalt = false;
        }


    }

    private bool CheckAttack(bool IOnEnemy)
    {
        for (int i = 0; i < _game.AllUnits.Count; i++)
        {
            Unit unitOponent = _game.AllUnits[i];
            Unit selectUnit = null;

            if (_game.selectSquade._AiUnits.Count > 0 && _game.selectSquade._AiUnits[0] != null && _game.selectSquade._AiUnits[0].unitMain != null)
                selectUnit = _game.selectSquade._AiUnits[0].unitMain;
            if (unitOponent == null || selectUnit == null) continue;


            if (unitOponent.State.ImEnemy != selectUnit.State.ImEnemy)
            {
                Vector3 mause = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                float distance = Vector2.Distance(mause, unitOponent.transform.position);
                if (distance < 1)
                {
                    AttackCursore();
                    SetDefalt = true;
                    IOnEnemy = true;
                }
            }
        }

        return IOnEnemy;
    }

    private bool ChachMineCursor(bool OnMinePos)
    {
        if (_game.selectSquade is not PawnSquadeAi)
            return false;

        foreach (var item in allMinePoints)
        {
            Vector3 mause = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            float distance = Vector2.Distance(mause, item.Key);
            if (distance <= item.Value)
            {
                MineCursore();
                SetDefalt = true;
                OnMinePos = true;
                break;
            }
        }
        return OnMinePos;
    }
}
