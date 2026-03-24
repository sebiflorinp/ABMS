using Domain.Actions;
using Domain.Agents;
using Domain.RNG;

namespace Domain.Conditions.ProbabilityCondition;

public class ProbabilityCondition : ICondition
{
    public double Probability { get; set; }
    public readonly IRNG RNG;

    public ProbabilityCondition(IRNG rng, double probability)
    {
        RNG = rng;
        Probability = probability;
    }
    
    public bool Evaluate(Agent agent, ActionContext actionContext)
    {
        return RNG.Chance(Probability);
    }
}