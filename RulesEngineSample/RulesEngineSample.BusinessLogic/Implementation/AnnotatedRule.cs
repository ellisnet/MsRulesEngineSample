using RulesEngine.Models;
using System.Collections.Generic;

namespace RulesEngineSample.Implementation;

public class AnnotatedRule : Rule
{
    public string RuleBusinessSource { get; set; }
    public string RuleExplanation { get; set; }
    public new IEnumerable<AnnotatedRule> Rules { get; set; }
}
