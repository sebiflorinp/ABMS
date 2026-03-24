using Domain.Actions;
using Domain.Agents;

namespace Domain.TargetSelectors;

public class RandomTargetSelector : ITargetSelector
{
    public List<Agent> SelectedTargets(Agent agent, ActionContext actionContext)
    {
        List<Agent> selectedAgents = new List<Agent>(); 
        
        Agent selectedAgent = actionContext.Rng.RandomAgentExceptSelf(actionContext.Agents, agent.Id);
        selectedAgents.Add(selectedAgent);
        
        return selectedAgents;
    }
}