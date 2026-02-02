namespace BookManagementSystem.Helper
{
    public class ApiResponse<T>
    {
        public string Message { get; set; } 
        public bool Status { get; set; }
        public T Data { get; set; }

        public static ApiResponse<T> Success(string message,T data)
        {
            return new ApiResponse<T>
            {
               Message = message,
                Status = true,
                Data = data
            };
        }

        public static ApiResponse<T> Failure(string message)
        {
            return new ApiResponse<T>
            {
                Message=message,
                Status = false,
                Data = default(T)
            };
        }
    }
}
