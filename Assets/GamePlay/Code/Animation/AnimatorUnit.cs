
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using Zenject;

public class AnimatorUnit : MonoBehaviour
{
    public SpriteRenderer spriteItem;
    protected Animator _animator;
    protected Move move;
    protected Unit UnitMain;
    protected GameMain game;
    public MainAudioController AudioControler;
    /*   [Inject]
       private void Construct(GameLiveRuner gameLive)
       {
           gameLive.RegisterYourself(this);
       }*/
    public virtual void Start()
    {
        UnitMain = transform.parent.GetComponent<Unit>();
        move = transform.parent.GetComponent<Move>();
        _animator = transform.GetComponent<Animator>();
        StartCoroutine(direction());
        game = GameMain.Instance;
        AudioControler = GameObject.FindGameObjectWithTag("MainAudioController").GetComponent<MainAudioController>();
    }
    public virtual void Update()
    {
        isIMoving();
        //direction();
    }
    public void isImAttacking(bool value)
    {
        if (UnitMain.Health.ImLive)
        {
            _animator.SetBool("Attack", value);
        }
    }
    public IEnumerator SetTrigerAttack(Vector2 position)
    {
        if (UnitMain.Health.ImLive)
        {
            directionForAttack(position);
            _animator.SetTrigger("AttackTriger");
            AttackSound();
        }
        yield return null;
    }
    public virtual void AttackSound()
    {

    }
    public virtual void Hit(int damage)
    {
        if (UnitMain.Health.ImLive)
        {
            _animator.Play("Hit");
            vizualTakeDamage(damage);

        }
    }
    protected void vizualTakeDamage(int damage)
    {
        float randX = Random.Range(-1f, 1f);
        Vector3 pos = transform.position;
        pos.x += randX;

        GameObject CurentObject = PublicResources.VizualDamageObj;
        List<GameObject> CurentList = game.TakeDamagePlayerObjects;
        if (UnitMain.State.ImEnemy)
        {
            CurentObject = PublicResources.VizualDamageObjEnemy;
            CurentList = game.TakeDamageEnemyObjects;
        }
        for (var i = 0; i < CurentList.Count; i++)
        {
            GameObject obj = CurentList[i];

            if (obj != null && !obj.activeInHierarchy)
            {
                obj.SetActive(true);
                obj.transform.position = pos;
                obj.GetComponent<VizualTakeDamage>().StartAnimation(damage);
                return;
            }
        }

        GameObject obj2 = Instantiate(CurentObject, Vector3.zero, Quaternion.identity);
        obj2.SetActive(true);
        obj2.transform.position = pos;
        obj2.GetComponent<VizualTakeDamage>().StartAnimation(damage);
    }
    //Move
    protected void isIMoving()
    {
        if (move.agent != null)
            _animator.SetBool("Walk", move.agent.velocity.magnitude >= 0.02f);

        if (UnitMain.State.IMoving != _animator.GetBool("Walk"))
            UnitMain.State.IMoving = _animator.GetBool("Walk");

    }
    protected IEnumerator direction()
    {
        while (true)
        {
            yield return null;
            if (move.agent == null) continue;


            yield return null;

            if (move.agent.velocity.magnitude > 0.1f)
            {
                if (move.agent.velocity.normalized.x > 0)
                {
                    //spriteItem.flipX = false;
                    yield return new WaitForSeconds(0.1f);
                    transform.localScale = new Vector3(1, 1, 1);
                }
                else
                {
                    yield return new WaitForSeconds(0.1f);
                    //spriteItem.flipX = true;
                    transform.localScale = new Vector3(-1, 1, 1);
                }
            }
            yield return null;
        }

    }
    protected void directionForAttack(Vector2 oponent)
    {
        Vector2 direction = oponent - new Vector2(transform.position.x, transform.position.y);

        if (direction.normalized.x > 0)
        {
            //spriteItem.flipX = false;
            transform.localScale = new Vector3(1, 1, 1);
        }
        else
        {
            //spriteItem.flipX = true;
            transform.localScale = new Vector3(-1, 1, 1);
        }
    }
    public void TakeDamageOpponent()
    {
        UnitMain.HitOpponent();
    }
    public void Death() => _animator.Play("Death");
    public void DestroyUnitGameObject()
    {
        UnitMain.DestroyGameObject();
    }

}



