using Domain.Agents;

namespace Domain.Effects.FieldValueEffect;

public static class FieldValueOperationExecutor
{
    public static int ApplyIntOperation(FieldValueEffectOperation operation, int initialValue, int fieldValue)
    {
        switch (operation)
        {
            case FieldValueEffectOperation.ChangeFieldValue:
                return fieldValue;
            case  FieldValueEffectOperation.AddFieldValue:
                return initialValue + fieldValue;
            case FieldValueEffectOperation.SubtractFieldValue:
                return initialValue - fieldValue;
            case FieldValueEffectOperation.MultiplyFieldValue:
                return initialValue * fieldValue;
            case FieldValueEffectOperation.DivideFieldValue:
                return initialValue / fieldValue;
            default:
                throw new ArgumentOutOfRangeException(nameof(operation), operation, null);
        }
    }

    public static bool ApplyBoolOperation(FieldValueEffectOperation operation, bool initialValue, bool fieldValue)
    {
        switch (operation)
        {
            case FieldValueEffectOperation.ChangeFieldValue:
                return fieldValue;
            default:
                throw new ArgumentOutOfRangeException(nameof(operation), operation, null);
        }
    }

    public static double ApplyDoubleOperation(FieldValueEffectOperation operation, double initialValue, double fieldValue)
    {
        switch (operation)
        {
            case FieldValueEffectOperation.ChangeFieldValue:
                return  fieldValue;
            case FieldValueEffectOperation.AddFieldValue:
                return initialValue + fieldValue;
            case FieldValueEffectOperation.SubtractFieldValue:
                return initialValue - fieldValue;
            case FieldValueEffectOperation.MultiplyFieldValue:
                return initialValue * fieldValue;
            case FieldValueEffectOperation.DivideFieldValue:
                return initialValue / fieldValue;
            default:
                throw new ArgumentOutOfRangeException(nameof(operation), operation, null);
        }
    }

    public static string ApplyStringOperation(FieldValueEffectOperation operation, string initialString,
        string fieldValue)
    {
        switch (operation)
        {
            case FieldValueEffectOperation.ChangeFieldValue:
                return fieldValue;
            default:
                throw new ArgumentOutOfRangeException(nameof(operation), operation, null);
        }
    }
}