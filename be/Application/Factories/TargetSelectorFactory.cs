using Application.DTOs;
using Application.Factories.Interfaces;
using Application.Parsers;
using Domain.Actions;
using Domain.Agents;
using Domain.TargetSelectors;

namespace Application.Factories;

public class TargetSelectorFactory : ITargetSelectorFactory
{
    public ITargetSelector CreateTargetSelector(TargetSelectorConfigDto targetSelectorConfigDto)
    {
        switch (TargetSelectorTypeParser.Parse(targetSelectorConfigDto.Target))
        {
            case TargetSelectorType.Self:
                return new SelfTargetSelector();
            case TargetSelectorType.OtherAgents:
                return new OtherTargetSelector();
            case TargetSelectorType.ParticularAgent:
                return new ParticularTargetSelector(targetSelectorConfigDto.SelectedAgentId);
            case TargetSelectorType.AllAgents:
                return new AllTargetSelector();
            case TargetSelectorType.RandomAgent:
                return new RandomTargetSelector();
            default:
                throw new ArgumentException($"Invalid targetSelectorType: {targetSelectorConfigDto.Target}");
        }
    }
}