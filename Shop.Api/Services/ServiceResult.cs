namespace Shop.Api.Services;

public sealed record ServiceResult<T>(
  bool IsSuccess,
  T? Value,
  string? Error,
  ServiceErrorCode ErrorCode
)
{
    public static ServiceResult<T> Success(T value)
    {
        return new ServiceResult<T>(true, value, null, ServiceErrorCode.None);
    }

    public static ServiceResult<T> Failure(string error, ServiceErrorCode errorCode)
    {
        return new ServiceResult<T>(false, default, error, errorCode);
    }
}
