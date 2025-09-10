namespace STM.Domain.Entities;

public class UserDepartment
{
    public Guid UserId { get; set; }
    public Guid DepartmentId { get; set; }
    public Guid PositionId { get; set; }
}