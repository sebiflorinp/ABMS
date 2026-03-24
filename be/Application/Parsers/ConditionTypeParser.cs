using Domain.Conditions;

namespace Application.Parsers;

public static class ConditionTypeParser
{
    public static ConditionType Parse(string conditionType)
    {
        switch (conditionType)
        {
            case "FieldComparison":
                return ConditionType.FieldComparison;
            case "ProbabilityComparison":
                return ConditionType.ProbabilityComparison;
            default:
                throw new NotImplementedException();
        }
    }
}