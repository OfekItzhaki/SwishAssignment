namespace DogGroomingQueue.Application.Exceptions;

public abstract class AppException : Exception
{
    public int StatusCode { get; }

    protected AppException(string message, int statusCode) : base(message)
    {
        StatusCode = statusCode;
    }
}

public class ValidationException : AppException
{
    public Dictionary<string, string[]>? Errors { get; }

    public ValidationException(string message) : base(message, 400) { }

    public ValidationException(string message, Dictionary<string, string[]> errors)
        : base(message, 400)
    {
        Errors = errors;
    }
}

public class BusinessRuleException : AppException
{
    public BusinessRuleException(string message) : base(message, 400) { }
}

public class UnauthorizedException : AppException
{
    public UnauthorizedException(string message = "Invalid username or password")
        : base(message, 401) { }
}

public class ForbiddenException : AppException
{
    public ForbiddenException(string message = "You do not own this appointment")
        : base(message, 403) { }
}

public class NotFoundException : AppException
{
    public NotFoundException(string message = "Resource not found")
        : base(message, 404) { }
}

public class ConflictException : AppException
{
    public ConflictException(string message = "Resource already exists")
        : base(message, 409) { }
}
