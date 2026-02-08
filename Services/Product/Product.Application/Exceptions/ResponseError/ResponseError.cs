using System;
using System.Text.Json.Serialization;

namespace Product.Application.Exceptions.ResponseError
{
    public class ResponseError
    {
        public bool Succeeded { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? Details { get; set; }
        public int? ErrorCode { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public object? Data { get; set; }

        public ResponseError() { }

        public ResponseError(string message, int? errorCode = null)
        {
            Succeeded = false;
            Message = message;
            ErrorCode = errorCode;
        }
    }
}
