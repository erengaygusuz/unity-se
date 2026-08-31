namespace Fotbiler.UnityDesignPatterns.CommandPattern
{
    public interface ICommand
    {
        string Name { get; }

        bool Execute();

        void Undo();
    }
}
