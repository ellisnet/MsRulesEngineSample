using RulesEngineSample.Composition;
using System;
using System.IO;
using System.Xml.Serialization;

namespace RulesEngineSample.Outbound;

public class ErpPayloadLineItem
{
    public int SequenceNumber { get; set; }
    public string Item { get; set; }
}

public class ErpPayload : IComposable
{
    public int PayloadId { get; set; } = (int)(DateTime.Now.Subtract(new DateTime(2025, 10, 1)).TotalSeconds);
    public int SourcePayloadId { get; set; }

    [RulesBasedStringValue(succeededRuleName: "DeterminePayloadType.IsOrderPayloadType", setValue: "O")]
    [RulesBasedStringValue(succeededRuleName: "DeterminePayloadType.IsPurchaseOrderPayloadType", setValue: "P")]
    public string PayloadType { get; set; } = string.Empty; //A default value that will be overwritten by one of the values above

    public string CustomerId { get; set; }
    public ErpPayloadLineItem[] LineItems { get; set; }

    public string ToXml()
    {
        using var writer = new StringWriter();
        var serializer = new XmlSerializer(GetType());
        serializer.Serialize(writer, this);
        var result = writer.ToString();
        return result;
    }
}
