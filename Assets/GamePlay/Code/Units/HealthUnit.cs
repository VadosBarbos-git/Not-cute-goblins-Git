using System;

public class HealthUnit
{

    public Action<int> TakeDamageAction;
    public int CurentHealth { get; private set; }
    public int MaxHealth { get; private set; }
    public bool ImLive { get; private set; }

    public HealthUnit(int maxHealth)
    {
        MaxHealth = maxHealth;
        CurentHealth = maxHealth;
        ImLive = true;

    }
    public void TakeDamage(int damage)
    {
        if (!ImLive) return;

        if (CurentHealth - damage < 0)
        {
            ImLive = false;
            CurentHealth = 0;
        }
        else
        {
            CurentHealth -= damage;
        }
        TakeDamageAction?.Invoke(damage);
    }
}

