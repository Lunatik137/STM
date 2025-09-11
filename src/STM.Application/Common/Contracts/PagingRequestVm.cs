namespace STM.Application.Common.Contracts;

public record PagingRequestVm(
    int PageSize = 10,
    int PageNumber = 1,
    string TextSearch = "");
