using FluentAssertions;
using RulesEngineSample.Implementation;
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace RulesEngineSample.Tests.Workflows;

public class PayloadTypeTests
{
    private readonly ITestOutputHelper _output;

    public PayloadTypeTests(ITestOutputHelper output)
    {
        _output = output ?? throw new ArgumentNullException(nameof(output));
    }

    [Fact]
    public async Task can_load_and_deserialize_PayloadType_workflow()
    {
        var workflowFilename = "PayloadType.json";
        var workflowJson = await EmbeddedResourceHelper.GetResourceAsString($"Workflows/{workflowFilename}",
            rootNamespace: GetType().Namespace!.Replace(".Tests.Workflows", ""),
            assembly: typeof(EmbeddedResourceHelper).Assembly);
        workflowJson.Should().NotBeNullOrWhiteSpace();

        var workflow = JsonSerializer.Deserialize<List<AnnotatedRuleWorkflow>>(workflowJson, 
            new JsonSerializerOptions
            {
            ReadCommentHandling = JsonCommentHandling.Skip,
            });
        workflow.Should().NotBeNull();

        //Output
        var reserialized = JsonSerializer.Serialize(workflow, new JsonSerializerOptions
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.Never,
            WriteIndented = true,
        });

        _output.WriteLine($"Read the following workflow from '{workflowFilename}':");
        _output.WriteLine(reserialized);
    }
}
