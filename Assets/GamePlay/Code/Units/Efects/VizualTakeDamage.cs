using TMPro;
using UnityEngine;

public class VizualTakeDamage : MonoBehaviour
{
    private Animator Anim;
    private TextMeshPro textM;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnEnable()
    {
        Anim = GetComponentInChildren<Animator>();
        textM = GetComponentInChildren<TextMeshPro>();
    }
    public void StartAnimation(int damage, bool crit = false)
    {
        if (crit)
        {
            textM.text = damage.ToString();
            Anim.SetTrigger("CritHit");
        }
        else
        {
            textM.text = damage.ToString();
            Anim.SetTrigger("MainHit");
        }
    }
    public void CloseThisObject()
    {
        Anim.StopPlayback();
        gameObject.SetActive(false);
    }


}
