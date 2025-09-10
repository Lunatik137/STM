using STM.Application.Common.Repositories;
using STM.Domain.Entities;
using BSS;

namespace STM.Infrastructure.Repositories;

public class PositionRepository : IPositionRepository
{
    public string GetAll(out List<Position> positions, int pageNumber, int pageSize, string? searchText,
        out int total)
    {
        positions = [];
        total = 0;
        var msg = DBM_RO.GetList("usp_Position_GetAll", new
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                SearchText = searchText
            },
            out List<PositionDto> data);
        if (msg.Length > 0) return msg;

        positions = data.Select(x => new Position
        {
            Id = x.Id,
            Name = x.Name,
            Level = x.Level,
            Note = x.Note,
            IsDeleted = x.IsDeleted,
            Type = x.Type
        }).ToList();
        return string.Empty;
    }

    public string CountAll(string? searchText, out int count)
    {
        return DBM.ExecStore("usp_Position_CountAll", new { SearchText = searchText }, out count);
    }

    public string GetById(Guid id, out Position? position)
    {
        return DBM_RO.GetOne("usp_Position_GetById", new { Id = id }, out position);
    }

    public string Create(Position position)
    {
        return DBM.ExecStore("usp_Position_Insert", new
        {
            Id = position.Id,
            Name = position.Name,
            Level = position.Level,
            Note = position.Note,
            CreatedBy = position.CreatedBy,
            Type = position.Type
        });
    }

    public string Update(Position position)
    {
        return DBM.ExecStore("usp_Position_Update", new
        {
            ID = position.Id,
            Name = position.Name,
            Level = position.Level,
            Note = position.Note,
            Type = position.Type,
            LastUpdatedBy = position.LastUpdatedBy
        });
    }

    public string Delete(Guid id, string lastUpdatedBy)
    {
        return DBM.ExecStore("usp_Position_Delete", new
        {
            ID = id,
            LastUpdatedBy = lastUpdatedBy
        });
    }

    public string GetCombobox(out List<STM.Application.Common.Contracts.LookupVm> positions)
    {
        return DBM_RO.GetList("usp_Position_GetCombobox", out positions);
    }

    private class PositionDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public int Level { get; set; }
        public string? Note { get; set; }
        public bool IsDeleted { get; set; }
        public int? Type { get; set; }
    }
}