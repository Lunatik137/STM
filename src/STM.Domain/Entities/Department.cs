using STM.Domain.Common;

namespace STM.Domain.Entities;

public class Department : AuditableEntity<Guid>
{
    public Guid? ParentId { get; set; }
    public string Name { get; set; } = null!;
    public int Level { get; set; } = 1;
    public bool IsDeleted { get; set; }
}