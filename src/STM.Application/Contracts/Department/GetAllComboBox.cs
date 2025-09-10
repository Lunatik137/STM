namespace STM.Application.Contracts.Department;

public sealed record DepartmentComboBoxVm(
    Guid DepartmentID,
    Guid? DepartmentParentID,
    int Level,
    string DepartmentName
);