namespace WebAPI.Models
{
    // Response DTO (Data Transfer Object)
    public class ApiResponse<T>
    {
         public bool Success { get; set; }

         public string ?Message { get; set; }

         public T ?Data { get; set; }

         public List<string> ?Errors { get; set; }

         public static ApiResponse<T> SuccessResponse(T data, string message = "Request successful.")
        {
            return new ApiResponse<T>
            {
                Success = true,
                Message = message,
                Data = data,
                Errors = null  
            };
        }

        // Static method for a failed response
        public static ApiResponse<T> ErrorResponse(string message, List<string> errors = null)
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = message,
                Data = default, // Default value for the data type
                Errors = errors ?? new List<string>()
            };
        }
    }
}
