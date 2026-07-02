namespace RoboteasyChat.Application.Common.Responses;

public abstract class ResponseBase;

public abstract class CreatedResponse : ResponseBase
{
    public abstract object? DataObj { get; }
}

public sealed class CreatedResponse<T>(T data) : CreatedResponse
{
    public T Data { get; } = data;

    public override object? DataObj => Data;
}

public abstract class OkResponse : ResponseBase
{
    public abstract object? DataObj { get; }
}

public sealed class OkResponse<T>(T data) : OkResponse
{
    public T Data { get; } = data;

    public override object? DataObj => Data;
}

public sealed class NoContentResponse : ResponseBase;

public sealed class UnauthorizedResponse(string message = "Usuário ou senha inválidos.") : ResponseBase
{
    public string Message { get; } = message;
}

public sealed class UnprocessableResponse(IReadOnlyCollection<string> errors) : ResponseBase
{
    public IReadOnlyCollection<string> Errors { get; } = errors;
}
