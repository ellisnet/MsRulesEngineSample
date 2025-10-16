using System;
using RulesEngine.Models;
using System.Collections.Generic;

namespace RulesEngineSample.Implementation;

public class AnnotatedRuleWorkflow : Workflow
{
    public string WorkflowBusinessSource { get; set; }
    public DateTimeOffset? WorkflowEffectiveDate { get; set; }
    public DateTimeOffset? WorkflowSunsetDate { get; set; }
    public string WorkflowExplanation { get; set; }
    public new IEnumerable<AnnotatedRule> Rules { get; set; }
}
