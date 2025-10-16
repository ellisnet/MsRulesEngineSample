using RulesEngine.Models;
using RulesEngineSample.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace RulesEngineSample.Evaluation;

public abstract class Evaluator<TEvaluatable> where TEvaluatable : IEvaluatable
{
    private record RulesEngineInstance(RulesEngine.RulesEngine Engine, string[] WorkflowNames);

    // ReSharper disable once StaticMemberInGenericType
    private static JsonSerializerOptions JsonOptions { get; } = new ()
        { ReadCommentHandling = JsonCommentHandling.Skip };

    private RulesEngineInstance _engineInstance;
    private readonly SemaphoreSlim _locker = new (1, 1);

    private async Task<RulesEngineInstance> GetRulesEngineInstance()
    {
        if (_engineInstance == null)
        {
            var locked = false;
            try
            {
                //Make sure that only one thread can be initializing _engineInstance
                locked = await _locker.WaitAsync(timeout: TimeSpan.FromSeconds(30));

                if (locked && _engineInstance == null)
                {
                    if (WorkflowFiles == null)
                    {
                        throw new InvalidOperationException(
                            $"Cannot retrieve necessary workflows when the list of {nameof(WorkflowFiles)} has not been set.");
                    }

                    var workflows = new List<Workflow>();

                    foreach (var file in WorkflowFiles)
                    {
                        var workflowJson = await EmbeddedResourceHelper.GetResourceAsString($"Workflows/{file}",
                            rootNamespace: GetType().Namespace!.Replace(".Evaluation", ""),
                            assembly: typeof(EmbeddedResourceHelper).Assembly);
                        if (!string.IsNullOrWhiteSpace(workflowJson))
                        {
                            workflows.AddRange(JsonSerializer.Deserialize<List<Workflow>>(workflowJson, JsonOptions));
                        }
                    }

                    var workflowNames = new List<string>();

                    foreach (var workflow in workflows)
                    {
                        var name = workflow.WorkflowName;
                        if (string.IsNullOrWhiteSpace(name))
                        {
                            throw new InvalidOperationException("Encountered a workflow with no name.");
                        }

                        if (workflowNames.Any(a => a.Trim().Equals(name.Trim(), StringComparison.InvariantCultureIgnoreCase)))
                        {
                            throw new InvalidOperationException($"Encountered multiple workflows with the same name: {name}");
                        }

                        workflowNames.Add(name);
                    }

                    _engineInstance = new RulesEngineInstance(
                        Engine: new RulesEngine.RulesEngine(workflows.ToArray()),
                        WorkflowNames: workflowNames.ToArray());
                }
            }
            finally
            {
                if (locked) { _locker.Release(); }
            }
        }

        return _engineInstance ?? throw new InvalidOperationException($"The {nameof(RulesEngineInstance)} could not be initialized.");
    }

    public abstract string[] WorkflowFiles { get; }

    public async Task<EvaluationResult> Evaluate(TEvaluatable item)
    {
        ArgumentNullException.ThrowIfNull(item, nameof(item));

        var instance = await GetRulesEngineInstance();

        var result = new List<RuleResultTree>();

        foreach (var name in instance.WorkflowNames)
        {
            result.AddRange(await instance.Engine.ExecuteAllRulesAsync(name, item));
        }

        return new EvaluationResult { RuleResults = result };
    }
}
