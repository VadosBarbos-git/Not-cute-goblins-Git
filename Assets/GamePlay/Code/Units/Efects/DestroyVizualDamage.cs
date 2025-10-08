using UnityEngine;

public class DestroyVizualDamage : MonoBehaviour
{
    public void CloseThisObject()
    {
        GetComponentInParent<VizualTakeDamage>().CloseThisObject();
    }
}
