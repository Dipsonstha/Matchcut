namespace MatchCut.Api.Contracts
{
    /// <summary>Shared JSON envelope for every MatchCut.Api controller.</summary>
    public class ApiResponse<T>
    {
        public bool Success { get; set; } = true;
        public T? Data { get; set; }
        public string? Message { get; set; }

        public static ApiResponse<T> Ok(T data) => new ApiResponse<T> { Success = true, Data = data };
        public static ApiResponse<T> Fail(string message) => new ApiResponse<T> { Success = false, Message = message };
    }

    public class ApiPagedResponse<T> : ApiResponse<IEnumerable<T>>
    {
        public int Total { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }

        public static ApiPagedResponse<T> Ok(IEnumerable<T> data, int total, int page, int pageSize) =>
            new ApiPagedResponse<T> { Success = true, Data = data, Total = total, Page = page, PageSize = pageSize };
    }
}
