
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public enum TypeResource
{
    Gold = 0,
    Wood = 1
}
public class GameMain : MonoBehaviour
{
    public MaxValueUnits valueUnitsText;
    [SerializeField]
    private int gold = 800;
    [SerializeField]
    private int wood = 800;
    private int maxUnitsOnMap = 8;
    public int MaxUnitsOnMap { get => maxUnitsOnMap; }
    private int _curentUnitsInMap = 0;
    public int CurentUnitsInMap { get { return _curentUnitsInMap; } private set { _curentUnitsInMap = value; ChangeValueUnits?.Invoke(); } }
    public Action ChangeValueUnits;
    public int GoldResours { get => gold; private set { gold = value; TextGoldResours(); } }
    public int WoodResours { get => wood; private set { wood = value; TextWoodResours(); } }
    public int CurentCostWood = 10000000;
    public int CurentCostGold = 10000000;
    public Home home;
    public float TimeInSecondsForWin = 200;
    public List<GameObject> EnemyHomes = new();
    public ControleText WoodText;
    public ControleText GoldText;
    [HideInInspector]
    public List<Unit> AllUnits = new();
    [HideInInspector]
    public List<BuildAndHealth> AllTowers = new();
    public static GameMain Instance;
    public GamePlayBar GameBar;
    public List<WaveGame> wavesGame = new();
    public fewResources GoldFewAnim;
    public fewResources WoodFewAnim;
    public List<GameObject> TakeDamagePlayerObjects = new();
    public List<GameObject> TakeDamageEnemyObjects = new();
    public static bool IWin = false;
    public GameObject PanelWiner;
    public GameObject PanelGameOver;
    public GameObject PanelLoadScene;



    //private List<Collider2D> SelectedCollidersByMouse = new();
    private List<Unit> SelectedUnitsByMouse = new();
    public ISelectable selectObject;
    [HideInInspector]
    public SquadAi selectSquade;
    private void Awake()
    {
        Instance = this;
        IWin = false;
    }
    private void Start()
    {
        if (GameBar != null)
            GameBar.SetAllWaveTime(wavesGame, TimeInSecondsForWin);
        TextGoldResours();
        TextWoodResours();
        for (int i = 0; i < 20; i++)
        {
            TakeDamagePlayerObjects.Add(Instantiate(PublicResources.VizualDamageObj, Vector3.zero, Quaternion.identity));
            TakeDamageEnemyObjects.Add(Instantiate(PublicResources.VizualDamageObjEnemy, Vector3.zero, Quaternion.identity));
        }
    }
    private void Update()
    {
        SpawnWaveEnemy();
        TryToWinGame();
    }
    public bool isSelectedSameUnit { get; private set; }
    /*  public void SelectCollidersInBox(Vector3 start, Vector3 end)
      {
          SelectedCollidersByMouse.Clear();

          Vector2 worldMin = Camera.main.ScreenToWorldPoint(new Vector3(start.x, start.y, Camera.main.nearClipPlane));
          Vector2 worldMax = Camera.main.ScreenToWorldPoint(new Vector3(end.x, end.y, Camera.main.nearClipPlane));


          Collider2D[] colliders = Physics2D.OverlapAreaAll(worldMin, worldMax, LayerMask.GetMask("MauseCanHighlight"));

          if (colliders.Length > 0 && colliders[0] != null)
          {
              isSelectedSameColliders = true;
              SelectedCollidersByMouse.Add(colliders[0]);
              colliders[0].transform.parent.GetComponent<SquadAi>().SelectSquade();

              FoundSelectObject(colliders[0].gameObject);
          }

      }*/
    public void SelectCollisionWithautColliders(Vector3 start, Vector3 end)
    {

        SelectedUnitsByMouse.Clear();


        Vector2 worldMin = Camera.main.ScreenToWorldPoint(new Vector3(start.x, start.y, Camera.main.nearClipPlane));
        Vector2 worldMax = Camera.main.ScreenToWorldPoint(new Vector3(end.x, end.y, Camera.main.nearClipPlane));

        Vector2 minXY = new();
        Vector2 maxXY = new();
        minXY.x = worldMax.x < worldMin.x ? worldMax.x - 0.1f : worldMin.x - 0.1f;
        minXY.y = worldMax.y < worldMin.y ? worldMax.y - 0.1f : worldMin.y - 0.1f;

        maxXY.x = worldMax.x > worldMin.x ? worldMax.x + 0.1f : worldMin.x + 0.1f;
        maxXY.y = worldMax.y > worldMin.y ? worldMax.y + 0.1f : worldMin.y + 0.1f;

        foreach (var item in AllUnits)
        {
            if (item == null) continue;
            if (item.State.ImEnemy) continue;

            float x = item.transform.position.x;
            float y = item.transform.position.y;
            if (x <= maxXY.x && x >= minXY.x)
            {
                if (y <= maxXY.y && y >= minXY.y)
                {
                    SelectedUnitsByMouse.Add(item);
                }
            }
        }
        if (SelectedUnitsByMouse.Count > 0 && SelectedUnitsByMouse[0] != null)
        {
            isSelectedSameUnit = true;
            selectObject = SelectedUnitsByMouse[0];
            selectSquade = SelectedUnitsByMouse[0].SquadAiComponent;
            UnselectAllSquade();
            selectSquade.SelectSquade();
            SelectedUnitsByMouse.Clear();
        }
    }

    private void UnselectAllSquade()
    {
        for (var i = 0; i < AllUnits.Count; i++)
        {
            if (AllUnits[i] != null)
                AllUnits[i].SquadAiComponent.UnselectSquade();
        }
    }

    private void FoundSelectObject(GameObject gmaeObject)
    {
        foreach (var item in gmaeObject.transform.GetComponents<MonoBehaviour>())
        {
            if (item is ISelectable select)
            {
                selectObject = select;
                break;
            }

        }
    }
    public void SelectCollidersInPoint(Vector3 start)
    {

        SelectedUnitsByMouse.Clear();

        Vector2 worldPos = Camera.main.ScreenToWorldPoint(start);
        Vector2 minXY = new(worldPos.x - 1f, worldPos.y - 1f);
        Vector2 maxXY = new(worldPos.x + 1f, worldPos.y + 1f);

        foreach (var item in AllUnits)
        {
            if (item != null)
            {
                float x = item.transform.position.x;
                float y = item.transform.position.y;
                if (x < maxXY.x && x > minXY.x)
                {
                    if (y < maxXY.y && y > minXY.y)
                    {
                        SelectedUnitsByMouse.Add(item);
                    }
                }
            }
        }
        if (SelectedUnitsByMouse.Count > 0 && SelectedUnitsByMouse[0] != null)
        {
            isSelectedSameUnit = true;
            selectObject = SelectedUnitsByMouse[0];
            selectSquade = SelectedUnitsByMouse[0].SquadAiComponent;
            UnselectAllSquade();
            selectSquade.SelectSquade();
            SelectedUnitsByMouse.Clear();
        }
    }
    public void UnselectColliders()
    {
        isSelectedSameUnit = false;

        if (selectSquade != null)
            selectSquade.UnselectSquade();

        selectObject = null;
        selectSquade = null;


    }
    public void MoveSelectSquade(Vector2 pos)
    {

        if (isSelectedSameUnit && selectSquade != null)
        {
            selectSquade.MoveToPoint(pos);
        }
    }
    public void MoveSelectSquadeForAttack(Vector2 pos)
    {

        if (isSelectedSameUnit && selectSquade != null)
        {
            selectSquade.MoveToPointOneByOneIFYouCantAttack(pos);
        }
    }
    public void MineSameResourses(IMiningPoint miningPoint)
    {
        selectSquade.MineSameResourses(miningPoint);
    }
    public void AddWood(int value)
    {
        WoodResours += value;
    }
    public bool SpendWood(int value)
    {
        if (WoodResours - value < 0)
            return false;
        else
        {
            WoodResours -= value;
            return true;
        }
    }
    public void AddGold(int value)
    {
        GoldResours += value;
    }
    public bool SpendGold(int value)
    {
        if (GoldResours - value < 0)
            return false;
        else
        {
            GoldResours -= value;
            return true;
        }
    }
    public void TextGoldResours()
    {
        GoldText.ReadValue(GoldResours);
    }
    public void TextWoodResours()
    {
        WoodText.ReadValue(WoodResours);
    }
    public void AddSameUnits(Unit unit)
    {
        if (!AllUnits.Contains(unit))
            AllUnits.Add(unit);
    }
    public void DelateSameUnits(Unit unit, SquadAi squade)
    {
        if (AllUnits.Contains(unit))
        {
            int index = AllUnits.IndexOf(unit);
            AllUnits[index] = null;

            if (squade is PawnSquadeAi goblins || squade is SquadeArcherAi || squade is SquadeWarriorAi)
            {
                if (squade.UnityCount < 1)
                {
                    CurentUnitsInMap--;
                }
            }
        }
    }
    public void AddTowerToList(BuildAndHealth tower)
    {
        if (!AllTowers.Contains(tower))
            AllTowers.Add(tower);
    }
    public void DestroyTower(BuildAndHealth tower)
    {
        int index = AllTowers.IndexOf(tower);
        if (index >= 0)
        {
            AllTowers[index] = null;
        }
    }
    public void TryToByPawn()
    {
        if (CurentUnitsInMap < MaxUnitsOnMap)
        {

            if (CurentCostWood > WoodResours)
            {
                WoodFewAnim.CantBuy();
                return;
            }
            if (CurentCostGold > GoldResours)
            {
                GoldFewAnim.CantBuy();
                return;
            }
            SpendGold(CurentCostGold);
            SpendWood(CurentCostWood);
            GameObject squade = Instantiate(PublicResources.SquadePawn, transform.position, Quaternion.identity);
            float x = UnityEngine.Random.Range(-2, 2);
            float y = UnityEngine.Random.Range(-2, 2);
            squade.transform.position = new Vector3(x, y, 0);
            CurentUnitsInMap++;

        }
        else
        {
            valueUnitsText.AnimCantMore();
        }
    }

    public void BuildTowerOnPoint()
    {
        if (CurentCostWood > WoodResours)
        {
            WoodFewAnim.CantBuy();
            return;
        }
        if (CurentCostGold > GoldResours)
        {
            GoldFewAnim.CantBuy();
            return;
        }
        SpendGold(CurentCostGold);
        SpendWood(CurentCostWood);
        CurentCostWood = 10000000;
        CurentCostGold = 10000000;
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0;
        // Instantiate(PublicResources.PrefabTower, mousePos, Quaternion.identity);
        Instantiate(PublicResources.PrefabTowerWorkpiece, mousePos, Quaternion.identity);
        mousePos.y -= 1;
        MoveSelectSquade(mousePos);

    }
    public void CreateSketchTower()
    {
        Vector3 pos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        pos.z = 0;
        GameObject obj = Instantiate(PublicResources.SketchTowerObj, pos, Quaternion.identity);
        obj.GetComponent<SketchTower>().ConstructGame(this);
    }
    public void GameOver()
    {
        Debug.Log("GameOver");
        PanelGameOver.SetActive(true);
        Time.timeScale = 0;

    }
    public void ByWariors()
    {
        if (CurentCostWood > WoodResours)
        {
            WoodFewAnim.CantBuy();
            return;
        }
        if (CurentCostGold > GoldResours)
        {
            GoldFewAnim.CantBuy();
            return;
        }

        if (selectSquade is PawnSquadeAi pawnSquade)
        {
            if (CurentUnitsInMap > 1)
            {
                CurentUnitsInMap++;
                SpendGold(CurentCostGold);
                SpendWood(CurentCostWood);

                GameObject squade = Instantiate(PublicResources.SquadeWarior, transform.position, Quaternion.identity);
                Vector3 pos = pawnSquade.transform.GetChild(0).transform.position;
                for (int i = 0; i < squade.transform.childCount; i++)
                {
                    if (pawnSquade.transform.childCount > i)
                    {
                        pos = pawnSquade.transform.GetChild(i).transform.position;
                    }
                    else
                    {
                        pos.x += UnityEngine.Random.Range(-1, 1);
                    }
                    squade.transform.GetChild(i).transform.position = pos;
                }
                pawnSquade.DestroyALlSqude();
            }
            else
            {
                valueUnitsText.AnimCantMore();
            }
        }

    }
    public void ByArcher()
    {
        if (CurentCostWood > WoodResours)
        {
            WoodFewAnim.CantBuy();
            return;
        }
        if (CurentCostGold > GoldResours)
        {
            GoldFewAnim.CantBuy();
            return;
        }
        if (selectSquade is PawnSquadeAi pawnSquade)
        {
            if (CurentUnitsInMap > 1)
            {
                SpendGold(CurentCostGold);
                SpendWood(CurentCostWood);
                CurentUnitsInMap++;
                GameObject squade = Instantiate(PublicResources.SquadeArcher, transform.position, Quaternion.identity);
                Vector3 pos = pawnSquade.transform.GetChild(0).transform.position;
                for (int i = 0; i < squade.transform.childCount; i++)
                {
                    if (pawnSquade.transform.childCount > i)
                    {
                        pos = pawnSquade.transform.GetChild(i).transform.position;
                    }
                    else
                    {
                        pos.x += UnityEngine.Random.Range(-1, 1);
                    }
                    squade.transform.GetChild(i).transform.position = pos;
                }
                pawnSquade.DestroyALlSqude();
            }
            else
            {
                valueUnitsText.AnimCantMore();
            }
        }

    }
    public void SpawnWaveEnemy()
    {
        for (int i = wavesGame.Count - 1; i >= 0; i--)
        {
            if (GameBar.CurentTime >= wavesGame[i].timeWave)
            {
                int tnt = wavesGame[i].TntGoblins;
                int torch = wavesGame[i].GoblinsTorch;
                while (tnt > 0 || torch > 0)
                {
                    for (int j = 0; j < EnemyHomes.Count; j++)
                    {
                        Vector3 posHome = EnemyHomes[j].transform.position;
                        posHome.x += UnityEngine.Random.Range(-1, 1);
                        posHome.y += UnityEngine.Random.Range(-1, 1);
                        if (tnt > 0)
                        {
                            Instantiate(PublicResources.SquadeTNTGoblins, posHome, Quaternion.identity);
                            tnt--;
                        }
                        if (torch > 0)
                        {
                            Instantiate(PublicResources.SquadeTorchGoblins, posHome, Quaternion.identity);
                            torch--;
                        }
                    }
                }
                wavesGame.RemoveAt(i);
            }
        }
    }
    public void TryToWinGame()
    {
        if (!IWin && GameBar != null && GameBar.CurentTime >= TimeInSecondsForWin)
        {
            int countEnemy = 0;
            for (int i = 0; i < AllUnits.Count; i++)
            {
                if (AllUnits[i] != null && AllUnits[i].State.ImEnemy)
                    countEnemy++;
            }
            if (countEnemy < 1)
            {
                IWin = true;
                WinGame();
            }
        }
    }
    public void WinGame()
    {
        Debug.Log("You Are Winner");
        saveResult();
        PanelWiner.SetActive(true);
        Time.timeScale = 0;
    }
    private void saveResult()
    {
        string nameScene = SceneManager.GetActiveScene().name;
        SaveManager.SaveBool(nameScene, true);
        SaveManager.SaveFloat("VolumeMusic", Settings.VolumeMusic);

    }

    public void LoadNextLevel()
    {

        int valueScene = SceneManager.GetActiveScene().buildIndex;
        valueScene++;

        if (valueScene < SceneManager.sceneCountInBuildSettings)
            StartCoroutine(loadScene(valueScene));
        else
            StartCoroutine(loadScene(0));
    }
    public void ExitToMainManu()
    {
        StartCoroutine(loadScene(0));
    }
    public void ReStartScene()
    {

        int valueScene = SceneManager.GetActiveScene().buildIndex;
        StartCoroutine(loadScene(valueScene));
    }
    private IEnumerator loadScene(int nomber)
    {
        Image image = PanelLoadScene.GetComponent<Image>();
        PanelLoadScene.SetActive(true);
        Time.timeScale = 1;
        while (image.color.a <= 0.98f)
        {
            yield return null;
            Color c = image.color;
            c.a = c.a + 0.01f;
            c.a = Mathf.Clamp01(c.a);
            image.color = c;
        }
        yield return null;
        SceneManager.LoadScene(nomber);
    }

}
