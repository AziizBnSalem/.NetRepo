namespace Library.Services;

public interface IRequestMarker
{
    Guid Id { get; }
}

public sealed class RequestMarker : IRequestMarker
{
    public Guid Id { get; } = Guid.NewGuid();
}
