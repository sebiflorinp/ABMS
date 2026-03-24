namespace Domain.Fields;

public class Field : IField
{
    public string Name { get; }
    public FieldType Type { get; }
    private object _value;
    
    public Field(string name, FieldType type, object value)
    {
        Name = name;
        Type = type;
        _value = value;
    }

    public object GetValue()
    {
        return _value;
    }

    public void SetValue(object value)
    {
        _value = value;
    }
    
}