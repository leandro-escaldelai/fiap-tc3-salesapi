namespace SalesApi.Application.Exceptions;

public class ApplicationLayerException : Exception
{
    public ApplicationLayerException(string message) : base(message) { }
}

public sealed class NotFoundException : ApplicationLayerException
{
    public NotFoundException(string message) : base(message) { }
}

public sealed class ConflictException : ApplicationLayerException
{
    public ConflictException(string message) : base(message) { }
}

public sealed class ForbiddenException : ApplicationLayerException
{
    public ForbiddenException(string message) : base(message) { }
}
