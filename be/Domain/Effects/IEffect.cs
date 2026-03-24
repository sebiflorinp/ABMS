using Domain.Actions;
using Domain.Agents;
using Domain.TargetSelectors;

namespace Domain.Effects;

public interface IEffect
{
    public ITargetSelector Selector { get; set; }
    public void Apply(Agent agent, ActionContext actionContext);
}