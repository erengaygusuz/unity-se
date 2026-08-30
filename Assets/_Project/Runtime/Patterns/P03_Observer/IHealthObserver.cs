namespace Fotbiler.UnityDesignPatterns.ObserverPattern
{
    public interface IHealthObserver
    {
        void OnHealthChanged(HealthSnapshot snapshot);
    }
}
