using System;

namespace RulesEngineSample.Composition;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = true)]
public class RulesBasedStringValueAttribute : Attribute
{
    public string SucceededRuleName { get; }
    public string SetValue { get; }

    public RulesBasedStringValueAttribute(string succeededRuleName, string setValue)
    {
        SucceededRuleName = (!string.IsNullOrWhiteSpace(succeededRuleName))
            ? succeededRuleName.Trim()
            : throw new ArgumentException("Value cannot be null or blank.", nameof(succeededRuleName));
        SetValue = setValue ?? throw new ArgumentNullException(nameof(setValue), "Value cannot be null.");
    }
}
