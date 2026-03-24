using Domain.Agents;

namespace Domain.Actions;

public interface IAction
{
    public void Execute(Agent agent, ActionContext context);
}