namespace Domain.Fields;

public interface IField
{
    string Name { get; }
    FieldType Type { get; }
    object GetValue();
    void SetValue(object value);
}