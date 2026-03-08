namespace Inventory.Application.DTOs;

/// <summary>Non-generic operation result used by existing Inventory service methods.</summary>
public class OperationResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public Dictionary<string, object>? Data { get; set; }
}

/// <summary>Generic operation result used by the new Admin Store service methods.</summary>
public class OperationResult<T>
{
    public bool Succeeded { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }

    public static OperationResult<T> Ok(T data, string message = "Success")
        => new() { Succeeded = true, Message = message, Data = data };

    public static OperationResult<T> Fail(string message)
        => new() { Succeeded = false, Message = message };
}
