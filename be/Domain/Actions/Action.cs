using Domain.Agents;
using Domain.Conditions;
using Domain.Effects;
using Domain.TargetSelectors;

namespace Domain.Actions;

public class Action : IAction
{
    public string Name { get; set; }
    
    public List<ICondition> Conditions { get; }
    public List<IEffect> Effects { get; }

    

    public Action(string name, List<ICondition> conditions, List<IEffect> effects)
    {
        Name = name;
        Conditions = conditions;
        Effects = effects;
    }

    public void Execute(Agent agent, ActionContext context)
    {
        foreach (ICondition condition in Conditions)
        {
            if (!condition.Evaluate(agent, context))
            {
                return;
            }
        }
        

        foreach (IEffect effect in Effects)
        {
            var targets = effect.Selector.SelectedTargets(agent, context);
            foreach (var target in targets)
            {
                effect.Apply(target, context);
            }
        }
    }
}