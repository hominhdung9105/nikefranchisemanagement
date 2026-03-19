namespace Shared.Common.Exceptions;

public class ApiException : Exception
{
    public int HttpStatus { get; }
    public int CustomCode { get; }

    public ApiException(string message, int httpStatus = 400, int customCode = 0)
        : base(message)
    {
        HttpStatus = httpStatus;
        CustomCode = customCode;
    }
}
