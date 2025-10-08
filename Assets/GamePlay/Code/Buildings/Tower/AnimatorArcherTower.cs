using System.Collections;
using UnityEngine; 

public class AnimatorArcherTower : MonoBehaviour 
{
    public Animator animTower;
    private Animator animArcher;
    private TowerArcherAi towerAi;

    

    public void Start()
    {
        animArcher = GetComponent<Animator>();
        towerAi = GetComponentInParent<TowerArcherAi>();
        towerAi.HP.TakeDamageAction += hitTower;
    }
    public IEnumerator SetTrigerAttack(Vector2 posOponent)
    {
        yield return null;
        if (towerAi.HP.ImLive)
        {
            directionForAttack(posOponent);
            animArcher.SetTrigger("AttackTriger");
        }
        yield return null;
    }
    public void CreateArow()
    {
        towerAi.CriateArow();
    }

    private void directionForAttack(Vector2 posOponent)
    {
        Vector2 direction = posOponent - new Vector2(transform.position.x, transform.position.y);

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
    private void hitTower(int value2)
    {
        animArcher.SetTrigger("Hit");
        animTower.SetTrigger("Hit");
    }
}
