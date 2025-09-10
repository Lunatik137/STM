using STM.Application.Common.Contracts;
using STM.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using STM.Application.Common.Contracts;
using STM.Domain.Entities;

namespace STM.Application.Common.Repositories;

public interface IPositionRepository
{
    string GetAll(out List<Position> positions, int pageNumber, int pageSize, string? searchText, out int total);
    string GetById(Guid id, out Position? position);
    string Create(Position position);
    string Update(Position position);
    string Delete(Guid id, string lastUpdatedBy);
    string GetCombobox(out List<LookupVm> positions);
    string CountAll(string? searchText, out int count);
}
