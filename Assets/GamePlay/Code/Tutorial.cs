using System.Collections;
using UnityEngine;

public class Tutorial : MonoBehaviour
{
    public GameObject Step2;
    public GameObject Step3;
    public GameObject Step4;
    public GameObject Step5;
    public GameObject Step6;
    public GameObject Step7;
    public GameObject Step8;
    public GameObject Step9;
    public GameObject Step9Sprits;
    public GamePlayBar Bar;
    void Start()
    {
        Bar.CanIStart = false;
    }

    public GameObject HomePanel;
    public GameObject MakeBuildings;
    bool firsTimeStep2 = false;
    bool firsTimeStep3 = false;
    bool firsTimeStep4 = false;
    bool firsTimeStep5 = false;
    bool firsTimeStep6 = false;
    bool firsTimeStep7 = false;
    bool firsTimeStep8 = false;
    // Update is called once per frame
    void Update()
    {
        OpenHomePanel();
        BuySameUnits();
        SelectSquade();
        BuildOpen();
        Click();
        BuyOneMorePown();
    }
    void OpenHomePanel()
    {
        if (!firsTimeStep2 && HomePanel.activeInHierarchy)
        {
            firsTimeStep2 = true;
            Step2.SetActive(false);
            Step3.SetActive(true);
        }
    }
    void BuySameUnits()
    {
        if (!firsTimeStep3 && GameMain.Instance.AllUnits.Count > 0)
        {
            firsTimeStep3 = true;
            Step3.SetActive(false);
            Step4.SetActive(true);
        }
    }
    void SelectSquade()
    {
        if (!firsTimeStep4 && GameMain.Instance.selectSquade)
        {
            firsTimeStep4 = true;
            Step4.SetActive(false);
            Step5.SetActive(true);
        }
    }
    void BuildOpen()
    {
        if (!firsTimeStep5 && MakeBuildings.activeInHierarchy)
        {
            firsTimeStep5 = true;
            Step5.SetActive(false);
            Step6.SetActive(true);

        }
        if (firsTimeStep5 && !firsTimeStep6 && !MakeBuildings.activeInHierarchy)
        {
            firsTimeStep6 = true;
            Step6.SetActive(false);
            Step7.SetActive(true);

        }
    }
    void Click()
    {
        if (!firsTimeStep7 && firsTimeStep6)
        {
            if (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1))
            {
                firsTimeStep7 = true;
                Step7.SetActive(false);
                Step8.SetActive(true);

            }
        }
    }
    void BuyOneMorePown()
    {
        if (firsTimeStep7 && !firsTimeStep8 && GameMain.Instance.CurentUnitsInMap > 1)
        {
            firsTimeStep8 = true;
            Step8.SetActive(false);
            Step9.SetActive(true);
            Step9Sprits.SetActive(true);
            StartCoroutine(closeTutor());
        }
    }
    IEnumerator closeTutor()
    {
        yield return new WaitForSeconds(8);
        Step9.SetActive(false);
        Step9Sprits.SetActive(false);
        Bar.CanIStart = true;
    }

}
