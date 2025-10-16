using RulesEngineSample.Composition;
using RulesEngineSample.Evaluation;
using RulesEngineSample.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace RulesEngineSample.Outbound;

public class ErpPayloadBuilder : RulesBasedBuilder<ErpPayload>
{
    public ErpPayload BuildPayload(IncomingPayload incoming, EvaluationResult evaluationResult)
    {
        ArgumentNullException.ThrowIfNull(incoming, nameof(incoming));
        ArgumentNullException.ThrowIfNull(evaluationResult, nameof(evaluationResult));

        var result = CreateFromSource(incoming, (inbound) =>
        {
            var outboundLineItems = new List<ErpPayloadLineItem>();

            if (inbound.LineItems?.Any() ?? false)
            {
                var sequenceNumber = 0;
                foreach (var inboundItem in inbound.LineItems.OrderBy(o => o.LineNumber))
                {
                    sequenceNumber++;
                    outboundLineItems.Add(new ErpPayloadLineItem
                    {
                        SequenceNumber = sequenceNumber,
                        Item = (string.IsNullOrWhiteSpace(inboundItem.Item))
                         ? "(unknown item)"
                         : inboundItem.Item.Trim()
                    });
                }
            }

            var outbound = new ErpPayload
            {
                SourcePayloadId = inbound.Id,
                CustomerId = inbound.CustomerId?.Trim() ?? string.Empty,
                LineItems = outboundLineItems.ToArray()
            };

            return outbound;
        });

        SetRulesBasedValues(result, evaluationResult);

        return result;
    }
}
