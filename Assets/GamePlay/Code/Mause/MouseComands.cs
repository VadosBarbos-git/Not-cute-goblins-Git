
using UnityEngine;

public class MouseComands
{
    private GameMain _game;
    public MouseComands(GameMain game)
    {
        _game = game;
    }

    public void MakeSameComands(Collider2D collider)
    {
        if (collider.GetComponent<IMiningPoint>() == null)
        {
            throw new System.Exception("Отсуцтвует наследник класса IMiningPoint");
        }
        else
        {
            _game.MineSameResourses(collider.GetComponent<IMiningPoint>());
        }
    }
    public void MakeSameComands(Vector3 position)
    {
        if (CursoreChange.CursorIsAttack)
        {
            moveToForAttack(position);
        }
        else
        {
            moveTo(position);
        }
    }

    private void moveTo(Vector3 position)
    {
        _game.MoveSelectSquade(position);
    }
    private void moveToForAttack(Vector3 position)
    {
        _game.MoveSelectSquadeForAttack(position);

    }
}
