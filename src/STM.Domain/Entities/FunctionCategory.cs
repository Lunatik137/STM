using STM.Domain.Common;

namespace STM.Domain.Entities;

public class FunctionCategory : Entity<int>
{
    public string Identity { get; set; } = null!;
    public string Description { get; set; } = null!;
    public int Type { get; set; }
}