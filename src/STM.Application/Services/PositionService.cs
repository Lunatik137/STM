using ErrorOr;
using STM.Application.Common.Contracts;
using STM.Application.Common.Extensions;
using STM.Application.Common.Interfaces;
using STM.Application.Common.Repositories;
using STM.Application.Contracts.Position;
using STM.Domain.Constant;
using STM.Domain.Entities;

namespace STM.Application.Services;

public interface IPositionService
{
    Task<ErrorOr<PaginatedListWithPermissions<PositionVm>>> GetAll(GetAllPositionRequest request);
    Task<ErrorOr<(PositionDetailVm, Dictionary<string, bool> ButtonShow)>> GetDetail(GetPositionDetailRequest request);
    Task<ErrorOr<Success>> Create(CreatePositionRequest request);
    Task<ErrorOr<Success>> Update(UpdatePositionRequest request);
    Task<ErrorOr<Success>> Delete(Guid id);
    Task<ErrorOr<List<LookupVm>>> GetCombobox();
}

public class PositionService : IPositionService
{
    private readonly IPositionRepository _positionRepository;
    private readonly IRoleService _roleService;
    private readonly IUser _user;

    public PositionService(IPositionRepository positionRepository, IRoleService roleService, IUser user)
    {
        _positionRepository = positionRepository;
        _roleService = roleService;
        _user = user;
    }

    public async Task<ErrorOr<PaginatedListWithPermissions<PositionVm>>> GetAll(GetAllPositionRequest request)
    {
        var positionsResult = await _positionRepository.GetAll(request.PageNumber, request.PageSize, request.SearchText);
        if (positionsResult.IsError)
            return positionsResult.Errors;

        var countResult = await _positionRepository.CountAll(request.SearchText);
        if (countResult.IsError)
            return countResult.Errors;

        var buttonShow = new Dictionary<string, bool>
        {
            {
                ButtonShow.IsVisitTab,
                _roleService.HasFunction(_user.Id!, Category.Position, ButtonShow.IsVisitTab, out var isVisitTab)
                    .Length <= 0 && isVisitTab
            },
            {
                ButtonShow.IsCreate,
                _roleService.HasFunction(_user.Id!, Category.Position, ButtonShow.IsCreate, out var isCreate)
                    .Length <= 0 && isCreate
            },
            {
                ButtonShow.IsUpdate,
                _roleService.HasFunction(_user.Id!, Category.Position, ButtonShow.IsUpdate, out var isUpdate)
                    .Length <= 0 && isUpdate
            },
            {
                ButtonShow.IsDelete,
                _roleService.HasFunction(_user.Id!, Category.Position, ButtonShow.IsDelete, out var isDelete)
                    .Length <= 0 && isDelete
            },
            {
                ButtonShow.IsDetail,
                _roleService.HasFunction(_user.Id!, Category.Position, ButtonShow.IsDetail, out var isDetail)
                    .Length <= 0 && isDetail
            }
        };

        var response = new PaginatedListWithPermissions<PositionVm>(
            countResult.Value,
            positionsResult.Value.Select(x => new PositionVm(x.Id, x.Name, x.Level, x.Note, x.Type)).ToList(),
            buttonShow
        );
        return response;
    }

    public async Task<ErrorOr<(PositionDetailVm, Dictionary<string, bool> ButtonShow)>> GetDetail(GetPositionDetailRequest request)
    {
        var result = await _positionRepository.GetById(request.Id);
        if (result.IsError)
            return result.Errors;

        if (result.Value is null)
            return Error.NotFound(description: "Không tìm thấy vị trí".ToUserError());

        var buttonShow = new Dictionary<string, bool>
        {
            {
                ButtonShow.IsDetail,
                _roleService.HasFunction(_user.Id!, Category.Position, ButtonShow.IsDetail, out var isDetail)
                    .Length <= 0 && isDetail
            },
            {
                ButtonShow.IsUpdate,
                _roleService.HasFunction(_user.Id!, Category.Position, ButtonShow.IsUpdate, out var isUpdate)
                    .Length <= 0 && isUpdate
            },
            {
                ButtonShow.IsDelete,
                _roleService.HasFunction(_user.Id!, Category.Position, ButtonShow.IsDelete, out var isDelete)
                    .Length <= 0 && isDelete
            }
        };
        var response = new PositionDetailVm(result.Value.Id, result.Value.Name, result.Value.Level, result.Value.Note, result.Value.Type);
        // If you need to return buttonShow, consider a wrapper VM or tuple.
        return (response, buttonShow);
    }

    public async Task<ErrorOr<Success>> Create(CreatePositionRequest request)
    {
        var position = new Position
        {
            Id = Guid.CreateVersion7(),
            Name = request.Name,
            Level = request.Level,
            Note = request.Note,
            Type = request.Type,
            IsDeleted = false,
            CreatedBy = _user.Id
        };
        await _positionRepository.Create(position);
        return Result.Success;
    }

    public async Task<ErrorOr<Success>> Update(UpdatePositionRequest request)
    {
        var position = new Position
        {
            Id = request.Id,
            Name = request.Name,
            Level = request.Level,
            Note = request.Note,
            Type = request.Type,
            LastUpdatedBy = _user.Id
        };
        await _positionRepository.Update(position);
        return Result.Success;
    }

    public async Task<ErrorOr<Success>> Delete(Guid id)
    {
        await _positionRepository.Delete(id, _user.Id);
        return Result.Success;
    }

    public Task<ErrorOr<List<LookupVm>>> GetCombobox()
    {
        return _positionRepository.GetCombobox();
    }
}
