using Domain.Effects.FieldValueEffect;

namespace Application.Parsers;

public static class FieldValueOperationParser
{
    public static FieldValueEffectOperation Parse(string operation)
    {
        switch (operation)
        {
            case "ChangeValue":
                return FieldValueEffectOperation.ChangeFieldValue;
            case "AddValue":
                return FieldValueEffectOperation.AddFieldValue;
            case "SubtractValue":
                return FieldValueEffectOperation.SubtractFieldValue;
            case "MultiplyValue":
                return FieldValueEffectOperation.MultiplyFieldValue;
            case "DivideValue":
                return FieldValueEffectOperation.DivideFieldValue;
            default:
                throw new ArgumentException($"Invalid operation: {operation}");
        }
    }
}