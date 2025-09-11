using STM.Application.Common.Contracts;
using STM.Application.Common.Interfaces;
using STM.Application.Common.Repositories;
using STM.Application.Contracts.Position;
using STM.Domain.Constant;
using STM.Domain.Entities;

namespace STM.Application.Services;

public interface IPositionService
{
    string GetAll(GetAllPositionRequest request, out PaginatedListWithPermissions<PositionVm> response);

    string GetDetail(GetPositionDetailRequest request, out PositionDetailVm? response,
        out Dictionary<string, bool> buttonShow);

    string Create(CreatePositionRequest request);
    string Update(UpdatePositionRequest request);
    string Delete(Guid id);
    string GetCombobox(out List<LookupVm> positions);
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

    public string GetAll(GetAllPositionRequest request, out PaginatedListWithPermissions<PositionVm> response)
    {
        var msg = _positionRepository.GetAll(out var positions, request.PageNumber, request.PageSize,
            request.SearchText, out var total);
        if (msg.Length > 0)
        {
            response = null!;
            return msg;
        }

        msg = _positionRepository.CountAll(request.SearchText, out var count);
        if (msg.Length > 0)
        {
            response = null!;
            return msg;
        }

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

        response = new PaginatedListWithPermissions<PositionVm>(
            count,
            positions.Select(x => new PositionVm(x.Id, x.Name, x.Level, x.Note, x.Type)).ToList(),
            buttonShow
        );
        return string.Empty;
    }

    public string GetDetail(
        GetPositionDetailRequest request,
        out PositionDetailVm? response,
        out Dictionary<string, bool> buttonShow)
    {
        response = null;

        var msg = _positionRepository.GetById(request.Id, out var position);
        if (msg.Length > 0 || position == null)
        {
            buttonShow = new Dictionary<string, bool>();
            return msg.Length > 0 ? msg : "Không tìm thấy vị trí";
        }

        buttonShow = new Dictionary<string, bool>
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
        response = new PositionDetailVm(position.Id, position.Name, position.Level, position.Note, position.Type);
        return string.Empty;
    }

    public string Create(CreatePositionRequest request)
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
        return _positionRepository.Create(position);
    }

    public string Update(UpdatePositionRequest request)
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
        return _positionRepository.Update(position);
    }

    public string Delete(Guid id)
    {
        return _positionRepository.Delete(id, _user.Id);
    }

    public string GetCombobox(out List<LookupVm> positions)
    {
        return _positionRepository.GetCombobox(out positions);
    }
}