using Domain.Agents;

namespace Domain.RNG;

public class RNG : IRNG
{
    public int Seed { get; set; } = 0;
    private readonly Random _random;

    public RNG()
    {
        _random = new Random(Seed);
    }
    
    public int RandomInt(int min, int max)
    {
        return  _random.Next(min, max);
    }

    public double RandomDouble(double min, double max)
    {
        return _random.NextDouble() * (max - min) + min;
    }

    public bool RandomBool()
    {
        return _random.NextDouble() > 0.5;
    }

    public bool Chance(double chanceOfSuccess)
    {
        return  _random.NextDouble() <= chanceOfSuccess;
    }

    public Agent RandomAgentExceptSelf(List<Agent> agents,  int selfId)
    {
        if (agents.Count <= 1)
            throw new InvalidOperationException("No valid agent to select.");

        Agent selectedAgent;

        do
        {
            int index = _random.Next(0, agents.Count);
            selectedAgent = agents[index];
        }
        while (selectedAgent.Id == selfId); 
        
        return selectedAgent; 
    }
}