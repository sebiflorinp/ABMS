using Domain.Conditions;

namespace Application.Parsers;

public static class ComparisonOperationParser
{
    public static ComparisonOperation Parse(string operation)
    {
        switch (operation)
        {
            case "Equal":
                return ComparisonOperation.Equal;
            case "NotEqual":
                return ComparisonOperation.NotEqual;
            case "LessThan":
                return ComparisonOperation.LessThan;
            case "LessThanOrEqual":
                return ComparisonOperation.LessThanOrEqual;
            case "GreaterThan":
                return ComparisonOperation.GreaterThan;
            case "GreaterThanOrEqual":
                return ComparisonOperation.GreaterThanOrEqual;
            default:
                throw new NotImplementedException();
        }
    }
}