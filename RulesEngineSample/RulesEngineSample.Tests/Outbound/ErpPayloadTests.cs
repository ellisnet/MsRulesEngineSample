using FluentAssertions;
using RulesEngineSample.Outbound;
using System;
using Xunit;
using Xunit.Abstractions;

namespace RulesEngineSample.Tests.Outbound;

public class ErpPayloadTests
{
    private readonly ITestOutputHelper _output;

    public ErpPayloadTests(ITestOutputHelper output)
    {
        _output = output ?? throw new ArgumentNullException(nameof(output));
    }

    [Fact]
    public void can_render_payload_as_xml()
    {
        //Arrange
        var payload = new ErpPayload
        {
            SourcePayloadId = 5,
            PayloadType = "O",
            CustomerId = "12345",
            LineItems = [
                new ErpPayloadLineItem
                {
                    SequenceNumber = 0,
                    Item = "R2-D2",
                },
                new ErpPayloadLineItem
                {
                    SequenceNumber = 1,
                    Item = "C-3PO",
                },
            ]
        };

        //Act
        var xml = payload.ToXml();

        //Assert
        xml.Should().NotBeNullOrWhiteSpace();

        //Output
        _output.WriteLine("The serialized XML is:");
        _output.WriteLine(xml);
    }
}
