namespace RazorPingApp.Services
{
    public interface IPingService
    {
        Task<PingResult> CheckReachabilityAsync(string address);
    }

    public class PingResult
    {
        public bool Success { get; set; }
        public long ResponseTime { get; set; }
        public string Status { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public int StatusCode { get; set; }
    }
}
