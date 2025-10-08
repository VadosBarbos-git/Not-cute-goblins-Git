using UnityEngine;

public class Home : BuildAndHealth, IBuild
{
    private HealthUnit _hp = new(1000);
    public HealthBar barHp;
    public override HealthUnit HP => _hp;
    public override void Start()
    {
        base.Start();
        HP.TakeDamageAction += takeDamage;
    }
    private void takeDamage(int value2)
    {
        if (HP.CurentHealth < 1)
        {
            GameMain.Instance.GameOver();
        }
        else
        {
            barHp.gameObject.SetActive(true);
            float value = (float)HP.CurentHealth / (float)HP.MaxHealth;
            barHp.ChangeHealthBar(value);
        }
    }
    private void GameOver()
    {

    }
    public HealthUnit GetHealth()
    {
        return HP;
    }

    public bool ImEnemy()
    {
        return false;
    }
}
