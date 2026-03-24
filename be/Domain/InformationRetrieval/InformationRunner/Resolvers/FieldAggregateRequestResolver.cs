using Domain.Actions;
using Domain.Agents;

namespace Domain.InformationRetrieval.InformationRunner.Resolvers;

public class FieldAggregateRequestResolver : IInformationRequestResolver
{
    private InformationRequest _informationRequest;
    private ActionContext _actionContext;

    public FieldAggregateRequestResolver(InformationRequest informationRequest, ActionContext actionContext)
    {
        _informationRequest = informationRequest;
        _actionContext = actionContext;
    }
    
    public InformationObject ResolveRequest()
    {
        string result = _informationRequest.FieldAggregateOperation switch
        {
            FieldAggregateOperation.Sum => ResolveSumAggregateOperation(_informationRequest.FieldToAggregate, _actionContext),
            FieldAggregateOperation.Max => ResolveMaxAggregateOperation(_informationRequest.FieldToAggregate, _actionContext),
            FieldAggregateOperation.Min => ResolveMinAggregateOperation(_informationRequest.FieldToAggregate, _actionContext),
            FieldAggregateOperation.Avg => ResolveAvgAggregateOperation(_informationRequest.FieldToAggregate, _actionContext),
            _ => throw new InvalidOperationException("Unsupported aggregate operation")
        };

        return new InformationObject()
        {
            InformationLabel = _informationRequest.InformationLabel,
            Value = result
        };
    }

    private List<double> ExtractNumericValues(string fieldToAggregate, ActionContext actionContext)
    {
        var values = new List<double>();

        foreach (var agent in actionContext.Agents)
        {
            var field = agent.Fields.FirstOrDefault(f => f.Name == fieldToAggregate);
            if (field == null) continue;

            var value = field.GetValue();
            if (value == null) continue;

            switch (value)
            {
                case int i:
                    values.Add(i);
                    break;
                case double d:
                    values.Add(d);
                    break;
                default:
                    throw new InvalidOperationException(
                        $"Agent {agent.Id} field '{fieldToAggregate}' has invalid type: {value.GetType().Name}");
            }
        }

        return values;
    }

    private string ResolveSumAggregateOperation(string fieldToAggregate, ActionContext actionContext)
    {
        return ExtractNumericValues(fieldToAggregate, actionContext)
            .Sum()
            .ToString();
    }

    private string ResolveMaxAggregateOperation(string fieldToAggregate, ActionContext actionContext)
    {
        var values = ExtractNumericValues(fieldToAggregate, actionContext);
        if (!values.Any()) return "0";

        return values.Max().ToString();
    }

    private string ResolveMinAggregateOperation(string fieldToAggregate, ActionContext actionContext)
    {
        var values = ExtractNumericValues(fieldToAggregate, actionContext);
        if (!values.Any()) return "0";

        return values.Min().ToString();
    }

    private string ResolveAvgAggregateOperation(string fieldToAggregate, ActionContext actionContext)
    {
        var values = ExtractNumericValues(fieldToAggregate, actionContext);
        if (!values.Any()) return "0";

        return values.Average().ToString();
    }
}