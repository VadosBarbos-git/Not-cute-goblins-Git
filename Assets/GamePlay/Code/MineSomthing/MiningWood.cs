using System.Drawing;
using UnityEngine;

public class MiningWood : IMiningPoint
{
    public Transform centerPoint;
    public Vector2 minMaxTimeMining;
    public Sprite sprite;
    public CircleCollider2D CircleForCursor;
    private void Start()
    {
        float radius = CircleForCursor.radius;
        CursoreChange cursore = GameObject.FindGameObjectWithTag("Mouse").GetComponent<CursoreChange>();
        cursore.AddMinePositio(centerPoint.position, radius);
    }

    public override Vector3 CenterPosition { get => centerPoint.position; protected set { } }
    public override Vector2 TimeMinMaxMining { get => minMaxTimeMining; protected set { } }
    public override Sprite SpriteResource { get => sprite; protected set { } }
    public override TypeResource ResourceType { get => TypeResource.Wood; protected set { } }

}
