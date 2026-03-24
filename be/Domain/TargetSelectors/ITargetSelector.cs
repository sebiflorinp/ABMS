using Domain.Actions;
using Domain.Agents;

namespace Domain.TargetSelectors;

public interface ITargetSelector
{
    public List<Agent> SelectedTargets(Agent agent, ActionContext actionContext);
}