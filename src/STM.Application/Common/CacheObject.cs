namespace STM.Application.Common;

public record CacheObject<TValue>(string Message, TValue Value);