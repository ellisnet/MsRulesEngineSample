using RulesEngineSample.Models;

namespace RulesEngineSample.Evaluation;

public class IncomingPayloadEvaluator : Evaluator<IncomingPayload>
{
    public override string[] WorkflowFiles { get; } = ["PayloadType.json"];
}
