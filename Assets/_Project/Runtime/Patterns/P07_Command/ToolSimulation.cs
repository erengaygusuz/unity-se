namespace Fotbiler.UnityDesignPatterns.CommandPattern
{
    public sealed class ToolSimulation
    {
        public bool IsActive { get; private set; }

        public bool SetActive(bool active)
        {
            if (IsActive == active)
            {
                return false;
            }

            IsActive = active;
            return true;
        }

        public void Reset()
        {
            IsActive = false;
        }
    }
}
