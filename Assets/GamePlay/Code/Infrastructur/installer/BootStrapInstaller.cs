
using System;
using UnityEngine;
using Zenject;

public class BootStrapInstaller : MonoInstaller
{

    public override void InstallBindings()
    {
        BindSystemFactory();
        BindMouse();
        BindCommon();
        BindCamera();

    }

    private void BindCamera()
    {
        Container.Bind<Camera>().FromComponentInHierarchy().AsSingle();
    }

    private void BindCommon()
    { 
        Container.Bind<GameMain>().FromComponentInHierarchy().AsSingle();
        Container.Bind<GameLiveRuner>().FromComponentInHierarchy().AsSingle();
    }
    private void BindMouse()
    {
        Container.BindInterfacesAndSelfTo<MouseInteractionTracker>().AsSingle(); 
        Container.BindInterfacesAndSelfTo<MouseComands>().AsSingle(); 
        Container.Bind<MouseInteractionVisualizer>().FromComponentInHierarchy().AsSingle(); 
        Container.Bind<CursoreChange>().FromComponentInHierarchy().AsSingle(); 
    }
    private void BindSystemFactory()
    {
        Container.Bind<ISystemFactory>().To<SystemFactory>().AsSingle();
    }


    /*  private void BindContexts()
      { 
          Container.Bind<GameContext>().FromInstance(Contexts.sharedInstance.game).AsSingle();
          Container.Bind<InputContext>().FromInstance(Contexts.sharedInstance.input).AsSingle();
          Container.Bind<EcsRunner>().FromComponentInHierarchy().AsSingle();
          Container.Bind<IInputService>().To<StandaloneInputService>().AsSingle();
          Container.BindInterfacesAndSelfTo<CameraProvider>().AsSingle();
      }

        */


}
