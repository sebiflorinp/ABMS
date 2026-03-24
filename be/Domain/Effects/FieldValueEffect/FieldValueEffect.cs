using Domain.Actions;
using Domain.Agents;
using Domain.TargetSelectors;

namespace Domain.Effects.FieldValueEffect;

public class FieldValueEffect : IEffect
{
    public string FieldName { get; set; }
    public object FieldValue { get; set; }
    public FieldValueEffectOperation FieldValueEffectOperation { get; set; }
    
    public ITargetSelector Selector { get; set; }

    public FieldValueEffect(
        string fieldName,
        object fieldValue,
        FieldValueEffectOperation fieldValueEffectOperation,
        ITargetSelector selector
        )
    {
        FieldName = fieldName;
        FieldValue = fieldValue;
        FieldValueEffectOperation = fieldValueEffectOperation;
        Selector = selector;
    }


    public void Apply(Agent targetAgent, ActionContext actionContext)
    {
        var initialFieldValue = targetAgent.Fields.FirstOrDefault(field => field.Name == FieldName)?.GetValue();
        if (initialFieldValue == null)
        {
            return;
        }

        object resultValue;

        if (initialFieldValue is int initialIntValue && FieldValue is int intValue)
        {
            resultValue = FieldValueOperationExecutor.ApplyIntOperation(FieldValueEffectOperation, initialIntValue, intValue);
        }
        else if (initialFieldValue is int initialIntValue2 && FieldValue is string stringValue2)
        {
            resultValue = FieldValueOperationExecutor.ApplyIntOperation(FieldValueEffectOperation, initialIntValue2, Int32.Parse(stringValue2));
        }
        else if (initialFieldValue is double initialDoubleValue && FieldValue is double doubleValue)
        {
            resultValue = FieldValueOperationExecutor.ApplyDoubleOperation(FieldValueEffectOperation, initialDoubleValue, doubleValue);
        } 
        else if (initialFieldValue is bool initialBoolValue && FieldValue is bool boolValue)
        {
            resultValue =  FieldValueOperationExecutor.ApplyBoolOperation(FieldValueEffectOperation, initialBoolValue, boolValue);
        }
        else if (initialFieldValue is string initialStringValue && FieldValue is string stringValue)
        {
            resultValue = FieldValueOperationExecutor.ApplyStringOperation(FieldValueEffectOperation, initialStringValue, stringValue);
        }
        else
        {
            throw new ArgumentOutOfRangeException(nameof(FieldValueEffectOperation), FieldValueEffectOperation, null);
        }
        
        targetAgent.Fields.FirstOrDefault(field => field.Name == FieldName)?.SetValue(resultValue);
    }
}