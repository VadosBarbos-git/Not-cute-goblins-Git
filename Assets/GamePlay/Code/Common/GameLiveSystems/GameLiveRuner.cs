using System.Collections.Generic;
using Assets.Code.Common.GameLiveSystems;
using UnityEngine;
using Zenject;

public class GameLiveRuner : MonoBehaviour
{
    private List<object> _classes = new();
    private ISystemFactory _factory;
    private GameMain game;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [Inject]
    private void Construct(ISystemFactory factory, GameMain game)
    {
        this.game = game;
        _factory = factory;
        _addClassToList();
    }
    private void _addClassToList()
    {
        _classes.Add(_factory.Create<MouseInteractionTracker>());
    }
    public void RegisterYourself(ISystem obj)
    {
        _classes.Add(obj);
         

    }
   
    void Start()
    {
        foreach (var item in _classes)
        {
            if (item is IStartSystem itemStart)
            {
                itemStart.StartVoid();
            }
        }
    }


    void Update()
    {
        foreach (var item in _classes)
        {
            if (item is IUpdateSystem itemStart)
            {
                itemStart.UpdateVoid();
            }
        }
    }
}
