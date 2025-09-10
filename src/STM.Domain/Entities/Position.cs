using STM.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.Domain.Entities;
public class Position : AuditableEntity<Guid>
{
    public string Name { get; set; } = null!;
    public int Level { get; set; } = 1;
    public string? Note { get; set; }
    public bool IsDeleted { get; set; }
    public int? Type { get; set; }
}
