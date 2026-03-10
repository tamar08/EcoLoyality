namespace EcoPoints_version2.Models
{
    public static class ApiResponseExtensions
    {
        // Success response
        public static ApiResponse Success(object? data, string message = "Success")
            => new ApiResponse
            {
                Status = true,
                Message = message,
                Data = data
            };

        // Fail response
        public static ApiResponse Fail(string message, List<string>? errors = null)
            => new ApiResponse
            {
                Status = false,
                Message = message,
                Errors = errors ?? new List<string>()
            };
    }
}