using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Application.Contracts.AttributeValue
{
    public sealed record GetAttributeValueDetailRequest(Guid Id);

    public sealed record AttributeValueDetailVm(
        Guid Id,
        Guid? AttributeId,
        string Val
    );
}
