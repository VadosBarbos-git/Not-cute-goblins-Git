using UnityEngine;

public class BuildAndHealth : MonoBehaviour
{
    public virtual HealthUnit HP { get; protected set; }
    protected GameMain _game;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public virtual void Start()
    {
        _game = GameObject.FindGameObjectWithTag("GameMain").GetComponent<GameMain>();
        _game.AddTowerToList(this);
    }

    // Update is called once per frame
    public virtual void Update()
    {

    }
}
