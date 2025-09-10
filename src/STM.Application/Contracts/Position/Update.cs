using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Application.Contracts.Position
{
    public sealed record UpdatePositionRequest(
        Guid Id,
        string Name,
        int Level,
        string? Note,
        int? Type
    );
}
