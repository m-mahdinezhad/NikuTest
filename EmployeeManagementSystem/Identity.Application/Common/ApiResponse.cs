namespace Identity.Application.Common;

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public T? Data { get; set; }

    public static ApiResponse<T> Fail(string message) => new() { Success = false, Message = message };
    public static ApiResponse<T> Ok(T data, string? message = null) => new() { Success = true, Data = data, Message = message };
}

public class PagedApiResponse<T> : ApiResponse<List<T>>
{
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }

    public static PagedApiResponse<T> OkPaged(List<T> data, int total, int page, int pageSize) =>
        new() { Success = true, Data = data, TotalCount = total, Page = page, PageSize = pageSize };
}
