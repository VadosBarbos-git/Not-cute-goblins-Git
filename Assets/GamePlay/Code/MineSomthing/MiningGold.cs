using UnityEngine;

public class MiningGold : IMiningPoint
{
    public Transform centerPoint;
    public Vector2 minMaxTimeMining;
    public Sprite sprite;
    public CircleCollider2D colidr;
    private void Start()
    {
        
        float radius = colidr.radius;
        CursoreChange cursore = GameObject.FindGameObjectWithTag("Mouse").GetComponent<CursoreChange>();
        cursore.AddMinePositio(centerPoint.position, radius);

    }
    public override Vector3 CenterPosition { get => centerPoint.position; protected set { } }
    public override Vector2 TimeMinMaxMining { get => minMaxTimeMining; protected set { } }
    public override Sprite SpriteResource { get => sprite; protected set { } }
    public override TypeResource ResourceType { get => TypeResource.Gold; protected set { } }



}
