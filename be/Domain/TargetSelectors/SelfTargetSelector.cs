using Domain.Actions;
using Domain.Agents;

namespace Domain.TargetSelectors;

public class SelfTargetSelector : ITargetSelector
{
    public List<Agent> SelectedTargets(Agent agent, ActionContext actionContext)
    {
        List<Agent> selectedAgents = new List<Agent>();
        selectedAgents.Add(agent);
        return selectedAgents;
    }
}