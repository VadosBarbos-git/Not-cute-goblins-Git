using UnityEngine;

public abstract class IMiningPoint : MonoBehaviour
{
    public abstract Vector3 CenterPosition { get; protected set; }
    public abstract Vector2 TimeMinMaxMining { get; protected set; }
    public abstract Sprite SpriteResource { get; protected set; }
    public abstract TypeResource ResourceType { get; protected set; }
   


}
