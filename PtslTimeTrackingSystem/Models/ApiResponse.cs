namespace PtslTimeTrackingSystem.Client.Models
{
    public class ApiResponse<T>
    {
        public int StatusCode { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }
    }

    public class TokenData
    {
        public string Token { get; set; } = string.Empty;
    }
}