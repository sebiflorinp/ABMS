using Domain.Actions;
using Domain.Agents;

namespace Domain.Conditions;

public interface ICondition
{
    bool Evaluate(Agent agent, ActionContext actionContext);
}