using RulesEngine.Models;
using System.Collections.Generic;
using System.Linq;

namespace RulesEngineSample.Evaluation;

public class EvaluationResult
{
    public IList<RuleResultTree> RuleResults { get; set; }

    public bool IsRuleSuccess(string ruleName)
    {
        var result = false;

        if ((!string.IsNullOrWhiteSpace(ruleName)) && (RuleResults?.Any() ?? false))
        {
            var nameParts = ruleName.Split('.');

            if (nameParts.Length == 1 && (!string.IsNullOrWhiteSpace(nameParts[0])))
            {
                var rule = RuleResults.FirstOrDefault(f => f.Rule.RuleName == ruleName);
                result = rule?.IsSuccess ?? false;
            }
            else if (nameParts.Length == 2
                     && (!string.IsNullOrWhiteSpace(nameParts[0]))
                     && (!string.IsNullOrWhiteSpace(nameParts[1])))
            {
                var rule = RuleResults.FirstOrDefault(f => f.Rule.RuleName == nameParts[0]);

                if (rule?.ChildResults?.Any() ?? false)
                {
                    var childRule = rule.ChildResults.FirstOrDefault(f => f.Rule.RuleName == nameParts[1]);
                    result = childRule?.IsSuccess ?? false;
                }
            }
        }

        return result;
    }
}
