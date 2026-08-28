namespace Precotex.Laboratorio.Application.Responses;

public sealed record Result<T>(T Data, string? Message = null);
