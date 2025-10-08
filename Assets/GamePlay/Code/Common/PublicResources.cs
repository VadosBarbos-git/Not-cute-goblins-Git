
using UnityEngine;

public class PublicResources : MonoBehaviour
{
    public Material _DefaultMaterial;
    public static Material DefaultMaterial;
    public Material _SelectMaterial;
    public static Material SelectMaterial;
    public Sprite _Gold;
    public Sprite _Wood;
    public static Sprite Gold;
    public static Sprite Wood;
    public GameObject _Arow;
    public static GameObject Arow;
    public GameObject _TntStick;
    public static GameObject TntStick;
    public GameObject _SketchTowerObj;
    public static GameObject SketchTowerObj;
    public GameObject _PrefabTower;
    public static GameObject PrefabTower;
    public GameObject _PrefabTowerWorkpiece;
    public static GameObject PrefabTowerWorkpiece;

    public GameObject _SquadePawn;
    public static GameObject SquadePawn;
    public GameObject _SquadeWarior;
    public static GameObject SquadeWarior;
    public GameObject _SquadeArcher;
    public static GameObject SquadeArcher;
    public GameObject _SquadeTorchGoblins;
    public static GameObject SquadeTorchGoblins;
    public GameObject _SquadeTNTGoblins;
    public static GameObject SquadeTNTGoblins;
    public GameObject _VizualDamageObj;
    public static GameObject VizualDamageObj;
    public GameObject _VizualDamageObjEnemy;
    public static GameObject VizualDamageObjEnemy;

    public GameObject _ScullUI;
    public static GameObject ScullUI;
    /*  [Inject]
      private void Construct(GameLiveRuner gameLive)
      {
          gameLive.RegisterYourself(this);
      }*/
    public void Awake()
    {
        DefaultMaterial = _DefaultMaterial;
        SelectMaterial = _SelectMaterial;
        Gold = _Gold;
        Wood = _Wood;
        Arow = _Arow;
        TntStick = _TntStick;
        SketchTowerObj = _SketchTowerObj;
        PrefabTower = _PrefabTower;
        PrefabTowerWorkpiece = _PrefabTowerWorkpiece;
        SquadePawn = _SquadePawn;
        SquadeWarior = _SquadeWarior;
        SquadeArcher = _SquadeArcher;
        ScullUI = _ScullUI;
        SquadeTorchGoblins = _SquadeTorchGoblins;
        SquadeTNTGoblins = _SquadeTNTGoblins;
        VizualDamageObj = _VizualDamageObj;
        VizualDamageObjEnemy = _VizualDamageObjEnemy;

    }

}
