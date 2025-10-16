using System.Collections.Generic;

namespace RulesEngineSample.Models;

public record PayloadLineItem(int LineNumber, string Item);

public class IncomingPayload : IEvaluatable
{
    public string Source { get; set; }
    public string PayloadType { get; set; }
    public string CustomerId { get; set; }
    public IList<PayloadLineItem> LineItems { get; set; }

    #region | IEvaluate implementation |

    public int Id { get; set; }

    #endregion
}
