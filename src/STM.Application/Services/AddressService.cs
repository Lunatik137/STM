using ErrorOr;
using STM.Application.Common.Extensions;
using STM.Application.Common.Interfaces;
using STM.Application.Common.Repositories;
using STM.Application.Contracts.Address;
using STM.Domain.Entities;

public interface IAddressService
{
    Task<ErrorOr<AddressVm?>> GetDefaultByCurrentUserAsync();
    Task<ErrorOr<List<AddressVm>>> GetMineAsync();
    Task<ErrorOr<AddressVm?>> GetByIdAsync(Guid id);
    Task<ErrorOr<Success>> CreateAsync(CreateAddressRequest req);
    Task<ErrorOr<Success>> UpdateAsync(UpdateAddressRequest req);
    Task<ErrorOr<Success>> DeleteAsync(Guid id);
}

public class AddressService : IAddressService
{
    private readonly IAddressRepository _repo;
    private readonly IUser _user;

    public AddressService(IAddressRepository repo, IUser user)
    {
        _repo = repo;
        _user = user;
    }

    public async Task<ErrorOr<List<AddressVm>>> GetMineAsync()
    {
        var res = await _repo.GetAllByUserAsync(Guid.Parse(_user.Id!));
        if (res.IsError) return res.Errors;
        return res.Value
            .Select(a => new AddressVm(a.Id, a.ShippingName, a.Phone, a.AddressText,
                                       a.Ward, a.District, a.Province, a.Country, a.Status, a.Type))
            .ToList();
    }

    public async Task<ErrorOr<AddressVm?>> GetDefaultByCurrentUserAsync()
    {

        var rs = await _repo.GetDefaultByUserAsync(Guid.Parse(_user.Id!));
        if (rs.IsError) return rs.Errors;

        var a = rs.Value;
        return a is null ? null : new AddressVm(
            a.Id, a.ShippingName, a.Phone, a.AddressText,
            a.Ward, a.District, a.Province, a.Country,
            a.Status, a.Type
        );
    }

    public async Task<ErrorOr<AddressVm?>> GetByIdAsync(Guid id)
    {
        var res = await _repo.GetByIdAsync(id);
        if (res.IsError) return res.Errors;
        var a = res.Value;
        return a is null ? null :
            new AddressVm(a.Id, a.ShippingName, a.Phone, a.AddressText,
                          a.Ward, a.District, a.Province, a.Country, a.Status, a.Type);
    }

    public async Task<ErrorOr<Success>> CreateAsync(CreateAddressRequest req)
    {
        var entity = new Address
        {
            Id = Guid.CreateVersion7(),
            UserId = Guid.Parse(_user.Id!),
            ShippingName = req.ShippingName,
            Phone = req.Phone,
            AddressText = req.Address,
            Ward = req.Ward,
            District = req.District,
            Province = req.Province,
            Country = string.IsNullOrWhiteSpace(req.Country) ? "Việt Nam" : req.Country!,
            Status = req.Status,
            Type = req.Type,
        };
        await _repo.CreateAsync(entity);
        return Result.Success;
    }

    public async Task<ErrorOr<Success>> UpdateAsync(UpdateAddressRequest req)
    {
        var entity = new Address
        {
            Id = req.Id,
            ShippingName = req.ShippingName,
            Phone = req.Phone,
            AddressText = req.Address,
            Ward = req.Ward,
            District = req.District,
            Province = req.Province,
            Country = string.IsNullOrWhiteSpace(req.Country) ? "Việt Nam" : req.Country!,
            Status = req.Status,
            Type = req.Type,
        };
        await _repo.UpdateAsync(entity);
        return Result.Success;
    }

    public async Task<ErrorOr<Success>> DeleteAsync(Guid id)
    {
        var res = await _repo.GetByIdAsync(id);
        if (res.Value.Status==1)
            return Error.Forbidden(description: "Không thể xoá địa chỉ mặc định".ToUserError());
        return await _repo.DeleteAsync(id).ContinueWith(_ => (ErrorOr<Success>)Result.Success);
    }
}
