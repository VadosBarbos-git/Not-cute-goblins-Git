



using UnityEngine;

namespace Assets.GamePlay.Code.Units
{
    public class FightUnit
    {
        private int damage = 0;
        private int critСhance = 10;
        public int Damage
        {
            get
            {
                if (Random.Range(0, 101) < critСhance)
                {
                    int halth = damage / 2;
                    return Random.Range(halth - 2, halth + 2);
                }
                return Random.Range(damage - 1, damage + 1);

            }
            private set {; }
        }
        public FightUnit(int damageMidle)
        {
            this.damage = damageMidle;
        }
    }
}
