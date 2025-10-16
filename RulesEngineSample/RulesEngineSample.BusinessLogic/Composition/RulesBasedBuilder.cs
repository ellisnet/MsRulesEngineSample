using RulesEngineSample.Evaluation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace RulesEngineSample.Composition;

public abstract class RulesBasedBuilder<TComposable> where TComposable : IComposable
{
    private IList<TAttribute> GetAttributes<TAttribute>(PropertyInfo propInfo) where TAttribute : Attribute =>
        propInfo.GetCustomAttributes<TAttribute>(inherit: true).ToArray();

    public TComposable CreateFromSource<TSource>(TSource source, Func<TSource, TComposable> factory) 
        where TSource : class
    {
        ArgumentNullException.ThrowIfNull(source, nameof(source));
        ArgumentNullException.ThrowIfNull(factory, nameof(factory));

        return factory(source);
    }

    public void SetRulesBasedValues(TComposable composable, EvaluationResult evalResult)
    {
        ArgumentNullException.ThrowIfNull(composable, nameof(composable));
        ArgumentNullException.ThrowIfNull(evalResult, nameof(evalResult));

        var composeType = typeof(TComposable);
        var properties = composeType.GetProperties();

        foreach (var property in properties)
        {
            foreach (var attrib in GetAttributes<RulesBasedStringValueAttribute>(property))
            {
                if (evalResult.IsRuleSuccess(attrib.SucceededRuleName))
                {
                    property.SetValue(composable, attrib.SetValue);
                    break;
                }
            }
        }
    }
}
