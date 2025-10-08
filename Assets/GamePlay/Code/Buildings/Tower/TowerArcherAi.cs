using System.Collections;
using System.Collections.Generic;
using Assets.GamePlay.Code.Units;
using Unity.VisualScripting;
using UnityEngine;

public class TowerArcherAi : BuildAndHealth
{
    public GameObject[] Fiers = new GameObject[4];
    private List<Unit> Opponents = new(); 
    private bool ImEnemy = false;
    private float DistanceAttack;
    private AnimatorArcherTower Anim;
    private Coroutine attack;
    private HealthUnit _hp = new(600);
    public override HealthUnit HP => _hp;
    public FightUnit Fight = new(40);
    [HideInInspector]
    public Unit CurentOpponent;
    public HealthBar HpBar;




    public override void Start()
    {
        base.Start();
        DistanceAttack = GetComponent<CapsuleCollider2D>().size.x / 2;
        Anim = GetComponentInChildren<AnimatorArcherTower>();
        HP.TakeDamageAction += BurnTower;
        HP.TakeDamageAction += destroyObj;
    }
    public override void Update()
    {
        if (HP.ImLive)
        {
            if (Opponents.Count > 0 && attack == null)
            {
                Unit curOponent = closeOponent(Opponents);

                if (curOponent != null)
                {
                    CurentOpponent = curOponent;
                    attack = StartCoroutine(Attack(curOponent));
                }
            }
            lookForOpponents();
        }
    }
    private void lookForOpponents()
    {
        Opponents.Clear();
        for (int i = 0; i < _game.AllUnits.Count; i++)
        {

            Unit unit = _game.AllUnits[i];
            if (unit == null || unit.transform == null) continue;

            if (unit.State.ImEnemy != ImEnemy)
            {
                if (unit == null) continue;

                if (Vector2.Distance(unit.transform.position, transform.position) < DistanceAttack)
                {
                    if (!Opponents.Contains(unit))
                        Opponents.Add(unit);
                }
            }
        }
    }
    private IEnumerator Attack(Unit curOponent)
    {
        yield return Anim.SetTrigerAttack(curOponent.transform.position);
        attack = null;
        yield return null;
    }
    protected Unit closeOponent(List<Unit> units)
    {
        for (int i = Opponents.Count - 1; i >= 0; i--)
        {
            if (Opponents[i] == null)
            {
                Opponents.RemoveAt(i);
            }
        }
        if (Opponents.Count < 1)
        {
            return null;
        }

        float distance = Vector2.Distance(transform.position, Opponents[0].Ai.transform.position);
        int index = 0;
        for (int i = 0; i < Opponents.Count; i++)
        {
            float distance2 = Vector2.Distance(transform.position, Opponents[i].Ai.transform.position);
            if (distance2 < distance)
            {
                distance = distance2;
                index = i;
            }
        }
        return Opponents[index];
    }
    public void CriateArow()
    {
        if (CurentOpponent != null)
        {
            GameObject arow = Instantiate(PublicResources.Arow, Anim.transform.position, Quaternion.identity);
            Arow script = arow.GetComponent<Arow>();
            script.Launch(Anim.transform.position, CurentOpponent, Fight);
        }
    }
    private void BurnTower(int value)
    {
        switch ((float)HP.CurentHealth / (float)HP.MaxHealth)
        {
            case > 0.8f:
                startBurnTown();
                break;
            case > 0.6f:
                startBurnTown(0);
                break;
            case > 0.4f:
                startBurnTown(1);
                break;
            case > 0.2f:
                startBurnTown(2);
                break;
            default:
                startBurnTown(3);
                break;

        }
        showHp();
    }
    private void showHp()
    {
        HpBar.gameObject.SetActive(true);
        float value = (float)HP.CurentHealth / (float)HP.MaxHealth;
        HpBar.ChangeHealthBar(value);
    }
    private void destroyObj(int value)
    {
        if (!HP.ImLive)
        {
            _game.DestroyTower(this);
            StartCoroutine(destroy());
        }
    }
    IEnumerator destroy()
    {
        yield return null;
        yield return null;
        Destroy(transform.parent.gameObject);
    }
    private void startBurnTown(int index = -1)
    {
        for (int i = 0; i < Fiers.Length; i++)
        {
            if (i <= index)
            {
                Fiers[i].SetActive(true);
            }
            else
            {
                Fiers[i].SetActive(false);
            }
        }
    }
}
