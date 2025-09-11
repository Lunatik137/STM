using STM.Domain.Common;

namespace STM.Domain.Entities;

public class Role : AuditableEntity<int>
{
    public Guid EntityId { get; set; } = Guid.CreateVersion7();
    public string Name { get; set; }
    public string Description { get; set; }
    public int Type { get; set; }
    public RoleStatus Status { get; set; } = RoleStatus.Active;
    public bool IsDeleted { get; set; }
    public List<Function> Functions { get; set; } = [];
}