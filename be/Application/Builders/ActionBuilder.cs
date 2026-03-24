using Application.Builders.Interfaces;
using Application.DTOs;
using Application.Factories.Interfaces;
using Domain.Actions;
using Action = Domain.Actions.Action;

namespace Application.Builders;

public class ActionBuilder : IActionBuilder
{
    private readonly IConditionFactory _conditionFactory;
    private readonly IEffectFactory _effectFactory;
    private readonly ITargetSelectorFactory _targetSelectorFactory;

    public ActionBuilder(
        IConditionFactory conditionFactory,
        IEffectFactory effectFactory,
        ITargetSelectorFactory targetSelectorFactory)
    {
        _conditionFactory = conditionFactory;
        _effectFactory = effectFactory;
        _targetSelectorFactory = targetSelectorFactory;
    }
    
    public IAction Build(ActionConfigDto actionConfig)
    {
        var conditions = actionConfig.Conditions
            .Select(c => _conditionFactory.CreateCondition(c))
            .ToList();

        var effects = actionConfig.Effects
            .Select(e => _effectFactory.CreateEffect(e))
            .ToList();


        return new Action(
            actionConfig.Name,
            conditions,
            effects);
    }
}