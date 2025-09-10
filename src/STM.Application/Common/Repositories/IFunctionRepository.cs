using STM.Domain.Entities;

namespace STM.Application.Common.Repositories;

public interface IFunctionRepository
{
    string GetAll(out List<Function> functions);
    string GetUserFunctions(string userId, out List<Function> functions);
    string GetRoleFunctions(string roleId, out List<Function> functions);
    string GetAllCategories(out List<FunctionCategory> categories);
}