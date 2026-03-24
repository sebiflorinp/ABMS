using Domain.TargetSelectors;

namespace Application.Parsers;

public static class TargetSelectorTypeParser
{
    public static TargetSelectorType Parse(string targetSelectorType)
    {
        switch (targetSelectorType) 
        {
            case "Self":
                return TargetSelectorType.Self;
            case "All":
                return TargetSelectorType.AllAgents;
            case "Other":
                return TargetSelectorType.OtherAgents;
            case "Particular":
                return TargetSelectorType.ParticularAgent;
            case "Random":
                return TargetSelectorType.RandomAgent;
            default:
                throw new ArgumentException($"Invalid targetSelectorType: {targetSelectorType}");
        }
    }
}