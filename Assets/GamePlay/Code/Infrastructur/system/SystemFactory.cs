using Assets.Code.Common.GameLiveSystems; 
using Zenject;

public class SystemFactory : ISystemFactory
{
    private DiContainer _container;
    public SystemFactory(DiContainer container)
    {
        _container = container;
    }
    public T Create<T>() where T : ISystem
    {
        return _container.Instantiate<T>();
    }

    public T Create<T>(params object[] arg) where T : ISystem
    {
        return _container.Instantiate<T>(arg);
    }
}
