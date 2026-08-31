namespace Fotbiler.UnityDesignPatterns.PrototypePattern
{
    public interface IPrototype<out T>
    {
        T Clone();
    }
}
