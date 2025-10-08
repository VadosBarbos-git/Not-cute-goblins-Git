using UnityEngine;

public class fewResources : MonoBehaviour
{
    private Animator anim;
    void Start()
    {
        anim = GetComponent<Animator>();
    }
    public void CantBuy()
    {
        anim.SetTrigger("CantSpend");
    }

    
}
