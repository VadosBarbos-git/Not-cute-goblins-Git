using Assets.Code.Common.GameLiveSystems;

public interface ISystemFactory
{
    public T Create<T>() where T : ISystem;
    public T Create<T>(params object[] arg) where T : ISystem;
}
