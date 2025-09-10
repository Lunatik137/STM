using BSS;
using FluentValidation;
using STM.Application.Common.Repositories;
using STM.Domain.Enums;

namespace STM.Application.Contracts.Role;

public sealed record UpdateRoleRequest(
    string RoleId,
    string Name,
    string Description,
    RoleStatus Status,
    int Type,
    bool IsDeleted,
    IEnumerable<int> FunctionIds);

public sealed class UpdateRoleRequestValidator : AbstractValidator<UpdateRoleRequest>
{
    public UpdateRoleRequestValidator(IRoleRepository roleRepository, IFunctionRepository functionRepository)
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Tên role không được để trống")
            .MaximumLength(100).WithMessage("Tên role không được quá 100 ký tự");

        RuleFor(x => x.Description)
            .MaximumLength(250).WithMessage("Mô tả không được quá 250 ký tự");

        RuleFor(x => x.Type)
            .Must(type =>
            {
                var msg = roleRepository.GetAllRoleType(out var roleTypes);
                if (msg.Length > 0)
                {
                    Log.WriteErrorLog(msg);
                    return false;
                }

                var typeSet = new HashSet<int>(roleTypes.Select(t => t.CodeValue));
                return typeSet.Contains(type);
            })
            .WithMessage("Loại tài khoản không hợp lệ");

        RuleFor(x => x.FunctionIds)
            .Must(functionIds =>
            {
                var msg = functionRepository.GetAll(out var functions);
                if (msg.Length > 0)
                {
                    Log.WriteErrorLog(msg);
                    return false;
                }

                var functionSet = new HashSet<int>(functions.Select(f => f.Id));
                return functionIds.All(functionSet.Contains);
            })
            .WithMessage("Tồn tại function không có trong hệ thống");
    }
}