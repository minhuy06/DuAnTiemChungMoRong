using WebsiteTCMR.Shared.DTOs.Common;

namespace WebsiteTCMR.Data.Services.Common;

public class ServiceResult<T>
{
    public int StatusCode { get; init; }
    public ApiResponse<T> Response { get; init; } = null!;
    public bool IsSuccess => Response.Success;

    public static ServiceResult<T> Ok(T data, string message = "Thành công") => new()
    {
        StatusCode = 200,
        Response = ApiResponse<T>.Ok(data, message)
    };

    public static ServiceResult<T> BadRequest(string message) => new()
    {
        StatusCode = 400,
        Response = ApiResponse<T>.Fail(message)
    };

    public static ServiceResult<T> Unauthorized(string message) => new()
    {
        StatusCode = 401,
        Response = ApiResponse<T>.Fail(message)
    };

    public static ServiceResult<T> Forbidden(string message) => new()
    {
        StatusCode = 403,
        Response = ApiResponse<T>.Fail(message)
    };

    public static ServiceResult<T> NotFound(string message) => new()
    {
        StatusCode = 404,
        Response = ApiResponse<T>.Fail(message)
    };

    public static ServiceResult<T> Conflict(string message) => new()
    {
        StatusCode = 409,
        Response = ApiResponse<T>.Fail(message)
    };
}
