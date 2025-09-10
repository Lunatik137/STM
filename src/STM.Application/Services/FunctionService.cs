using STM.Application.Common.Repositories;
using STM.Domain.Entities;

namespace STM.Application.Services;

public interface IFunctionService
{
    string GetAll(out List<Function> response);
}

public class FunctionService : IFunctionService
{
    private readonly IFunctionRepository _functionRepository;

    public FunctionService(IFunctionRepository functionRepository)
    {
        _functionRepository = functionRepository;
    }

    public string GetAll(out List<Function> response)
    {
        return _functionRepository.GetAll(out response);
    }
}