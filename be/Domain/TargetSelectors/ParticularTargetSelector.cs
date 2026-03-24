using Domain.Actions;
using Domain.Agents;

namespace Domain.TargetSelectors;

public class ParticularTargetSelector : ITargetSelector
{
    private int _selectedAgentId = 0;

    public ParticularTargetSelector(int selectedAgentId)
    {
        _selectedAgentId = selectedAgentId;
    }
    
    public List<Agent> SelectedTargets(Agent agent, ActionContext actionContext)
    {
        List<Agent> selectedAgents = new List<Agent>();
        var selectedAgent = actionContext.Agents.FirstOrDefault(agent => agent.Id == _selectedAgentId);

        if (selectedAgent == null)
        {
            throw new ArgumentException($"Agent {_selectedAgentId} does not exist");
        }
        
        selectedAgents.Add(selectedAgent);
        return selectedAgents;
    }
}