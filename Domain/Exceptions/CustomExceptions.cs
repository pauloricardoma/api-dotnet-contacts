namespace api_dotnet.Domain.Exceptions;

public class CustomApiException : Exception
{
    public int StatusCode { get; }
    public string Error { get; }

    public CustomApiException(string message, int statusCode, string error) : base(message)
    {
        StatusCode = statusCode;
        Error = error;
    }
}

public class BadRequestException : CustomApiException
{
    public BadRequestException(string message = "Bad Request")
        : base(message, 400, "Bad Request") { }
}

public class NotFoundException : CustomApiException
{
    public NotFoundException(string message = "Not Found")
        : base(message, 404, "Not Found") { }
}

public class ConflictException : CustomApiException
{
    public ConflictException(string message = "Conflict")
        : base(message, 409, "Conflict") { }
}
