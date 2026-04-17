namespace CoreBase.Application.DTOs;

/// <summary>
/// Base response DTO for all API responses
/// </summary>
public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public T? Data { get; set; }
    public IEnumerable<string>? Errors { get; set; }
    public string? CorrelationId { get; set; }

    public static ApiResponse<T> Ok(T data, string? message = null) => new()
    {
        Success = true,
        Message = message ?? "Operation completed successfully",
        Data = data
    };

    public static ApiResponse<T> Fail(string message, IEnumerable<string>? errors = null, string? correlationId = null) => new()
    {
        Success = false,
        Message = message,
        Errors = errors,
        CorrelationId = correlationId
    };
}

/// <summary>
/// Paged response DTO for paginated results
/// </summary>
public class PagedResponse<T> : ApiResponse<IEnumerable<T>>
{
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasPreviousPage => PageNumber > 1;
    public bool HasNextPage => PageNumber < TotalPages;

    public static PagedResponse<T> Create(IEnumerable<T> data, int pageNumber, int pageSize, int totalCount, string? message = null) => new()
    {
        Success = true,
        Message = message ?? "Operation completed successfully",
        Data = data,
        PageNumber = pageNumber,
        PageSize = pageSize,
        TotalCount = totalCount
    };
}
