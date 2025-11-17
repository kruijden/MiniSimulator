namespace MiniSimulator.BusinessLogic.Models
{
    /// <summary>
    /// Core definition of a team. For now it only has a name, offense, defense and aggression values.
    /// </summary>
    public class Team(string name, double offense, double defense, double aggression)
    {
        public string Name { get; private set; } = name;
        public double Offense { get; private set; } = offense;
        public double Defense { get; private set; } = defense;
        public double Aggression { get; private set; } = aggression;
    }
}
