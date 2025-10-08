using UnityEngine;

public class BuildSomthing : BuildAndHealth
{
    private HealthUnit _hp = new(100);
    public override HealthUnit HP => _hp;
    public int PointsBeforeConstruction = 30;
    public GameObject MainBuild;
    public BuildBar bar;
    private int points = 0;
    public override void Start()
    {
        base.Start();
    }
    private void OnEnable()
    {
        HP.TakeDamageAction += TakeDamage;
    }
    public void AddPoint()
    {
        points++;
        if (points >= PointsBeforeConstruction)
        {
            criateMainBuild();
            destroyMyself();
        }
        float value = (float)points / (float)PointsBeforeConstruction;
        bar.ChangeBuildBar(value);
    }
    void TakeDamage(int value2)
    {
        if (HP.CurentHealth < 1)
        {
            destroyMyself();
        }
    }
    private void destroyMyself()
    {
        Destroy(gameObject);
    }
    private void criateMainBuild()
    {
        Instantiate(MainBuild, transform.position, Quaternion.identity);
    }
}
