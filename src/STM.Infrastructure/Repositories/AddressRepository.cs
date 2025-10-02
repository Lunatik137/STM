using BSSA.Common.Data;
using ErrorOr;
using STM.Application.Common.Repositories;
using STM.Domain.Entities;

namespace STM.Infrastructure.Repositories;

public class AddressRepository : IAddressRepository
{
    public Task<ErrorOr<Address?>> GetDefaultByUserAsync(Guid userId)
        => DBMA.GetOneAsync<Address>("usp_Address_GetDefaultByUser", new { UserId = userId });
    public Task<ErrorOr<List<Address>>> GetAllByUserAsync(Guid userId)
        => DBMA.GetListAsync<Address>("usp_Address_GetAllByUser", new { UserId = userId });

    public Task<ErrorOr<Address?>> GetByIdAsync(Guid id)
        => DBMA.GetOneAsync<Address>("usp_Address_GetById", new { Id = id });

    public Task CreateAsync(Address a)
        => DBMA.ExecStoreAsync("usp_Address_Create", new
        {
            Id = a.Id,
            UserId = a.UserId,
            ShippingName = a.ShippingName,
            Phone = a.Phone,
            AddressText = a.AddressText,
            Ward = a.Ward,
            District = a.District,
            Province = a.Province,
            Country = a.Country,
            Status = a.Status,
            Type = a.Type 
        });

    public Task UpdateAsync(Address a)
        => DBMA.ExecStoreAsync("usp_Address_Update", new
        {
            Id = a.Id,
            ShippingName = a.ShippingName,
            Phone = a.Phone,
            AddressText = a.AddressText,
            Ward = a.Ward,
            District = a.District,
            Province = a.Province,
            Country = a.Country,
            Status = a.Status,
            Type = a.Type 
        });

    public Task DeleteAsync(Guid id)
        => DBMA.ExecStoreAsync("usp_Address_Delete", new { Id = id });
}
