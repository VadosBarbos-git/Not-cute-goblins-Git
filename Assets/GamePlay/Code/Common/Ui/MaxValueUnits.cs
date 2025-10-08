using TMPro;
using UnityEngine;

public class MaxValueUnits : MonoBehaviour
{
    public TextMeshProUGUI CurentValue;
    public TextMeshProUGUI MaxValue;
    public Animator anim;
    GameMain gameMain;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameMain = GameMain.Instance;
        gameMain.ChangeValueUnits += changeCurentUnits;
        CurentValue.text = gameMain.CurentUnitsInMap.ToString();
        MaxValue.text = gameMain.MaxUnitsOnMap.ToString();
    }
    private void changeCurentUnits()
    {
        CurentValue.text = gameMain.CurentUnitsInMap.ToString();
    }
    public void AnimCantMore()
    {
        anim.SetTrigger("CantMore");
    }
    // Update is called once per frame
    void Update()
    {

    }
}
