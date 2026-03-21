using Shared.Common.Exceptions;

namespace Shared.Common;

public class ApiResponse<T>
{
    public bool    Succeeded { get; set; }
    public int     Code      { get; set; }
    public string  Message   { get; set; } = string.Empty;
    public T?      Data      { get; set; }

    public static ApiResponse<T> Success(T data, string message = "Success")
        => new() { Succeeded = true, Code = 0, Message = message, Data = data };

    // public static ApiResponse<T> Success(string message = "Success")
    //     => new() { Succeeded = true, Code = 0, Message = message, Data = default };

    /// <summary>Tạo response lỗi từ ResponseError enum — đọc message + code từ attribute.</summary>
    public static ApiResponse<T> Fail(ResponseError error)
    {
        var attr = error.GetAttr();
        return new() { Succeeded = false, Code = attr.Code, Message = attr.Message, Data = default };
    }
}
