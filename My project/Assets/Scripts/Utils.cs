using UnityEngine;

public class ShowIfAttribute : PropertyAttribute
{
    public string conditionFieldName;
    public object value;

    public ShowIfAttribute(string conditionFieldName, object value)
    {
        this.conditionFieldName = conditionFieldName;
        this.value = value;
    }
}
