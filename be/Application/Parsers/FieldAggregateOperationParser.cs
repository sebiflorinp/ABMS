using Domain.InformationRetrieval.InformationRunner.Resolvers;

namespace Application.Parsers;

public static class FieldAggregateOperationParser
{
    public static FieldAggregateOperation? Parse(string operation)
    {
        switch (operation)
        {
            case "Sum":
                return FieldAggregateOperation.Sum;
            case "Avg":
                return FieldAggregateOperation.Avg;
            case "Min":
                return FieldAggregateOperation.Min;
            case "Max":
                return FieldAggregateOperation.Max;
            case null:
                return null;
            default:
                throw new ArgumentException($"Unknown field aggregate operation: {operation}");
        }
    }
}