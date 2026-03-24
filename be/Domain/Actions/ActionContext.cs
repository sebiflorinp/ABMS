using Domain.Agents;
using Domain.RNG;
using Domain.TargetSelectors;

namespace Domain.Actions;

public class ActionContext
{
    public List<Agent> Agents { get; }
    public IRNG Rng { get; }

    public ActionContext(List<Agent> agents, IRNG rng)
    {
        Agents = agents;
        Rng = rng;
    }
    
}