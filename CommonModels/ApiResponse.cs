namespace ContentStorageService.CommonModels
{
    /// <summary>
    /// Generic API response wrapper
    /// </summary>
    /// <typeparam name="T">The type of data being returned</typeparam>
    public class ApiResponse<T>
    {
        /// <summary>
        /// Indicates if the operation was successful
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// Response message
        /// </summary>
        public string Message { get; set; } = string.Empty;

        /// <summary>
        /// The actual data being returned
        /// </summary>
        public T Data { get; set; } = default(T)!;

        /// <summary>
        /// Optional error code
        /// </summary>
        public string? ErrorCode { get; set; }

        /// <summary>
        /// Create a successful response
        /// </summary>
        /// <param name="data">The data to return</param>
        /// <param name="message">Success message</param>
        /// <returns>Successful ApiResponse</returns>
        public static ApiResponse<T> SuccessResponse(T data, string message = "Operation completed successfully")
        {
            return new ApiResponse<T>
            {
                Success = true,
                Message = message,
                Data = data
            };
        }

        /// <summary>
        /// Create an error response
        /// </summary>
        /// <param name="message">Error message</param>
        /// <param name="errorCode">Optional error code</param>
        /// <returns>Error ApiResponse</returns>
        public static ApiResponse<T> ErrorResponse(string message, string? errorCode = null)
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = message,
                Data = default(T)!,
                ErrorCode = errorCode
            };
        }
    }
}
