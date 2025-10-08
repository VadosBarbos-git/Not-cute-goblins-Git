
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GamePlayBar : MonoBehaviour
{
    private GameMain game;


    public Image MainBar;
    private float timeGameInSeconds;
    [HideInInspector]
    public float CurentTime = 0;
    private float timer = 0;
    private float MaxdirectFromZeroScull = 120;
    public bool CanIStart = true;



    private List<float> allWaveTime = new();

    private List<GameObject> Sculls = new();
    void Start()
    {
        timeGameInSeconds = GameMain.Instance.TimeInSecondsForWin;
        game = GameMain.Instance;

    }
    public void SetAllWaveTime(List<WaveGame> waves, float timeSecond)
    {
        timeGameInSeconds = timeSecond;
        allWaveTime = new();
        for (int i = 0; i < waves.Count; i++)
        {
            allWaveTime.Add(waves[i].timeWave);
        }
        CriateSameWave();
    }
    // Update is called once per frame
    void Update()
    {
        if (CanIStart)
        {
            AddSameTime();
            smaeWave();
        }

    }
    private void CriateSameWave()
    {
        for (int i = 0; i < allWaveTime.Count; i++)
        {
            if (allWaveTime[i] > timeGameInSeconds) Debug.LogException(new Exception());

            float procentTime = (allWaveTime[i] / timeGameInSeconds) * 100;
            float OneProcent = MaxdirectFromZeroScull / 50;//почему 50 потомучто это ровно 50% отрезка 
            float PositionToAddForMakeScull = OneProcent * procentTime;

            pointScull(PositionToAddForMakeScull);
        }
    }
    private void pointScull(float position)
    {
        Vector3 pos = transform.position;
        pos.x = -MaxdirectFromZeroScull + position;
        pos.y = 0;
        GameObject obj2 = Instantiate(PublicResources.ScullUI, transform);
        obj2.GetComponent<RectTransform>().anchoredPosition = pos;
        Sculls.Add(obj2);
    }
    private void AddSameTime()
    {
        timer += Time.deltaTime;
        if (timer >= 1f)
        {
            CurentTime++;
            timer -= 1f;
            float valueProc = CurentTime / timeGameInSeconds;
            MainBar.fillAmount = valueProc;
        }

    }
    private void smaeWave()
    {
        for (int i = allWaveTime.Count - 1; i >= 0; i--)
        {
            if (CurentTime >= allWaveTime[i])
            {
                GameObject fier = Sculls[i].transform.GetChild(0).gameObject;
                fier.SetActive(true);
                StartCoroutine(Fier(fier));
                Sculls.RemoveAt(i);
                allWaveTime.RemoveAt(i);
            }
        }
    }
    IEnumerator Fier(GameObject objFier)
    {
        yield return new WaitForSeconds(10);
        objFier.SetActive(false);
    }
}
