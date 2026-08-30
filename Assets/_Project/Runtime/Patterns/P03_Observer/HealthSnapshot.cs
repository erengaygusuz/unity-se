namespace Fotbiler.UnityDesignPatterns.ObserverPattern
{
    public readonly struct HealthSnapshot
    {
        public int Current { get; }
        public int Maximum { get; }
        public float Normalized => (float)Current / Maximum;
        public bool IsDepleted => Current == 0;

        public HealthSnapshot(int current, int maximum)
        {
            Current = current;
            Maximum = maximum;
        }
    }
}
