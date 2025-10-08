using System.Collections;
using Assets.GamePlay.Code.Units;
using UnityEngine;

public class Ammunition : MonoBehaviour
{

    protected Vector2 startPoint;
    protected Vector2 targetPoint;
    public float flightTime = 1f;
    public float arcHeight = 2f;


    private float _timer;
    protected Vector2 _previousPosition;
    protected bool takeOff = false;
    private Unit mainUnit = null;
    private FightUnit fight = null;
    private Unit TargetUnit = null;


    public void Launch(Vector2 start, Vector2 targetPosUnit, Unit mainUnit)
    {
        startPoint = start;
        targetPoint = targetPosUnit;
        transform.position = start;
        _previousPosition = start;
        _timer = 0f;
        takeOff = true;

        this.mainUnit = mainUnit;
    }
    public void Launch(Vector2 start, Unit targetUnit, FightUnit fight)
    {
        startPoint = start;
        targetPoint = targetUnit.transform.position;
        transform.position = start;
        _previousPosition = start;
        _timer = 0f;
        takeOff = true;

        this.mainUnit = null;
        this.fight = fight;
        TargetUnit = targetUnit;
    }
    private void OnEnable()
    {
        StartCoroutine(Flight());
    }
    private void OnDestroy()
    {
        if (mainUnit != null)
        {
            mainUnit.HitOpponent();
        }
        else if (fight != null && TargetUnit != null)
        {
            TargetUnit.Health.TakeDamage(fight.Damage);
        }
        else
        {
            if (mainUnit != null)
                mainUnit.ClearAttack();
        }
    }
    IEnumerator Flight()
    {
        while (true)
        {
            yield return null;

            if (!takeOff) continue;

            _timer += Time.deltaTime;
            float t = Mathf.Clamp01(_timer / flightTime);

            // Прямая интерполяция
            Vector2 linearPos = Vector2.Lerp(startPoint, targetPoint, t);

            // Высота дуги (Y)
            float arc = arcHeight * 4 * t * (1 - t);
            Vector3 curvedPos = new Vector3(linearPos.x, linearPos.y + arc, 0f);

            // Устанавливаем позицию
            transform.position = curvedPos;

            rotation();

            if (t >= 1f)
            {
                break;
            }
            yield return null;
        }

        Destroy(gameObject);
    }

    protected virtual void rotation()
    {
        // Добавим вращение
        Vector2 direction = ((Vector2)transform.position - _previousPosition).normalized;
        if (direction != Vector2.zero)
            transform.right = direction;

        _previousPosition = transform.position;
    }
}
