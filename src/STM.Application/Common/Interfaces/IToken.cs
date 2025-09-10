namespace STM.Application.Common.Interfaces;

public interface IToken
{
    string? Id { get; }
    string? Expire { get; }
}