using Domain.Actions;
using Domain.Agents;

namespace Domain.TargetSelectors;

public class OtherTargetSelector : ITargetSelector
{
    public List<Agent> SelectedTargets(Agent agent, ActionContext actionContext)
    {
        List<Agent> selectedAgents = new List<Agent>();

        foreach (var contextAgent in actionContext.Agents)
        {
            if (contextAgent.Id != agent.Id)
            {
                selectedAgents.Add(contextAgent);
            }
        }

        return selectedAgents;
    }
}