namespace EspacoProgredir.Models
{
    public class ApiResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        // You can add a User object here if the API returns it
    }
}
