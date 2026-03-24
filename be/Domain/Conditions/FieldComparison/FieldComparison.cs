using Domain.Actions;
using Domain.Agents;
using Domain.Fields;

namespace Domain.Conditions.FieldComparison;

public class FieldComparison : ICondition
{
    public string FieldName { get; }
    public ComparisonOperation Operation { get; }
    public object ValueToCompare { get; }

    public FieldComparison(string fieldName, ComparisonOperation operation, object valueToCompare)
    {
        FieldName = fieldName;
        Operation = operation;
        ValueToCompare = valueToCompare;
    }
    
    public bool Evaluate(Agent agent, ActionContext actionContext)
    {
        IField? fieldToCompare = agent.Fields.Find(field => field.Name.Equals(FieldName));

        if (fieldToCompare == null)
        {
            return false;
        }
        
        Evaluator evaluator = new Evaluator(Operation, ValueToCompare, fieldToCompare.GetValue());

        return evaluator.Evaluate();
    }
}