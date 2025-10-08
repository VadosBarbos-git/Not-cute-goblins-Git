using UnityEngine;
using Zenject;

public class OutliningObject : MonoBehaviour 
{
    public bool IAmSelecting { get; private set; }

    private SpriteRenderer _sprite;
   /* [Inject]
    private void Construct(GameLiveRuner gameLive)
    {
        gameLive.RegisterYourself(this);
    }*/
    public void Start()
    {
        IAmSelecting = false;
        _sprite = transform.GetComponent<SpriteRenderer>();
    }
    public void SelectObject()
    {
        IAmSelecting = true;
        _sprite.material = PublicResources.SelectMaterial;
    }
    public void UnselectObject()
    {
        IAmSelecting = false;
        _sprite.material = PublicResources.DefaultMaterial;
    }
}
