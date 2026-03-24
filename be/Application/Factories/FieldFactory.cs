using Application.DTOs;
using Application.Factories.Interfaces;
using Domain.Fields;
using Domain.RNG;

namespace Application.Factories;

public class FieldFactory : IFieldFactory
{
    private readonly IRNG _rng;

    public FieldFactory(IRNG rng)
    {
        _rng = rng;
    }
    
    public IField CreateField(FieldConfigDto fieldConfig)
    {
        IField field;

        switch (fieldConfig.Type)
        {
            case "Integer":
                field = CreateInteger(fieldConfig.Name, fieldConfig.Value, fieldConfig.Min, fieldConfig.Max);
                break;
            case "Double":
                field = CreateDouble(fieldConfig.Name, fieldConfig.Value, fieldConfig.Min, fieldConfig.Max);
                break;
            case "Boolean":
                field = CreateBoolean(fieldConfig.Name, fieldConfig.Value);
                break;
            default:
                field = CreateString(fieldConfig.Name, fieldConfig.Value);
                break;
        }
        
        return field;
    }

    private IField CreateInteger(string name, string value, string? min, string? max)
    {
        if (value == "Random")
        {
            int minValue = int.Parse(min);
            int maxValue = int.Parse(max);
            return new Field(name, FieldType.Int, _rng.RandomInt(minValue, maxValue));
        }

        int fieldValue = int.Parse(value);
        return new Field(name, FieldType.Int, fieldValue);
    }
    
    private IField CreateDouble(string name, string value, string? min, string? max)
    {
        if (value == "Random")
        {
            double minValue = double.Parse(min);
            double maxValue = double.Parse(max);
            return new Field(name, FieldType.Double, _rng.RandomDouble(minValue, maxValue));
        }
        
        double fieldValue = double.Parse(value);
        return new Field(name, FieldType.Double, fieldValue);
    }

    private IField CreateBoolean(string name, string value)
    {
        if (value == "Random")
        {
            return new Field(name, FieldType.Bool, _rng.RandomBool());
        }
        
        bool fieldValue = Boolean.Parse(value);
        return new Field(name, FieldType.Bool, fieldValue);
    }

    private IField CreateString(string name, string value)
    {
        return new Field(name, FieldType.String, value);
    }
}