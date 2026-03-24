using Domain.Actions;
using Domain.Agents;

namespace Domain.TargetSelectors;

public class AllTargetSelector : ITargetSelector
{
    public List<Agent> SelectedTargets(Agent agent, ActionContext actionContext)
    {
        List<Agent> selectedAgents = new List<Agent>();
        foreach (var contextAgent in actionContext.Agents)
        {
            selectedAgents.Add(contextAgent);
        }
        
        return selectedAgents;
    }
}