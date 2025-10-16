using FluentAssertions;
using RulesEngineSample.Evaluation;
using RulesEngineSample.Models;
using RulesEngineSample.Outbound;
using System;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace RulesEngineSample.Tests.Models;

public class IncomingPayloadTests
{
    private readonly ITestOutputHelper _output;

    public IncomingPayloadTests(ITestOutputHelper output)
    {
        _output = output ?? throw new ArgumentNullException(nameof(output));
    }

    [Theory]
    [InlineData("Sample_IncomingPayload_Order.json")]
    [InlineData("Sample_IncomingPayload_PurchaseOrder.json")]
    [InlineData("Sample_IncomingPayload_no_payload_type.json")]
    public async Task rules_based_render_to_xml(string sampleFilename)
    {
        //Arrange
        var sampleJson = await EmbeddedResourceHelper.GetResourceAsString($"SampleFiles/{sampleFilename}",
            rootNamespace: GetType().Namespace!.Replace(".Models", ""),
            assembly: Assembly.GetExecutingAssembly());
        sampleJson.Should().NotBeNullOrWhiteSpace();

        _output.WriteLine($"The incoming JSON payload is:\n{sampleJson}");
        
        var sample = JsonSerializer.Deserialize<IncomingPayload>(sampleJson, 
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        sample.Should().NotBeNull();

        var evaluator = new IncomingPayloadEvaluator();
        var outboundBuilder = new ErpPayloadBuilder();

        //Act
        var evaluationResult = await evaluator.Evaluate(sample);
        evaluationResult.Should().NotBeNull();
        evaluationResult.RuleResults.Should().NotBeNullOrEmpty();
        var outboundPayload = outboundBuilder.BuildPayload(sample, evaluationResult);
        outboundPayload.Should().NotBeNull();

        //Assert
        foreach (var tree in evaluationResult.RuleResults)
        {
            tree.Rule.Should().NotBeNull();
            _output.WriteLine($"\nShowing Evaluation results for Rule '{tree.Rule.RuleName}':");
            var childResults = tree.ChildResults?.ToArray() ?? [];
            if (childResults.Length > 0)
            {
                _output.WriteLine($"  There are {childResults.Length} child results.");
                foreach (var child in childResults)
                {
                    _output.WriteLine($"    The result for child rule '{child.Rule.RuleName}' was - {nameof(child.IsSuccess)}: {child.IsSuccess}");
                }
            }
            else
            {
                _output.WriteLine($"  The result was - {nameof(tree.IsSuccess)}: {tree.IsSuccess}");
            }
        }

        //Checking rule success
        var ruleName = "DeterminePayloadType";
        _output.WriteLine($"\nChecking status of rule '{ruleName}' - success? {evaluationResult.IsRuleSuccess(ruleName)}");
        ruleName = "DeterminePayloadType.IsOrderPayloadType";
        _output.WriteLine($"Checking status of rule '{ruleName}' - success? {evaluationResult.IsRuleSuccess(ruleName)}");
        ruleName = "DeterminePayloadType.IsPurchaseOrderPayloadType";
        _output.WriteLine($"Checking status of rule '{ruleName}' - success? {evaluationResult.IsRuleSuccess(ruleName)}");

        //Report the outbound payload
        _output.WriteLine("\nAn Outbound ERP payload was created:");
        _output.WriteLine(outboundPayload.ToXml());
    }
}
