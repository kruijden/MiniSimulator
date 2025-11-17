namespace MiniSimulator.BusinessLogic
{
    /// <summary>
    /// A custom exception for simulation-related errors.
    /// </summary>
    [Serializable]
    public class SimulationException : Exception
    {
        public SimulationException() { }
        public SimulationException(string message) : base(message) { }
        public SimulationException(string message, Exception inner) : base(message, inner) { }
    }
}
